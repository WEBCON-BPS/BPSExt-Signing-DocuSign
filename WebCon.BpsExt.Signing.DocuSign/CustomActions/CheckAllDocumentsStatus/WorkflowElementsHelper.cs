using DocuSign.eSign.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents;
using WebCon.WorkFlow.SDK.Documents.Model;
using WebCon.WorkFlow.SDK.Tools.Data;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.CheckAllDocumentsStatus
{
    internal class WorkflowElementsHelper
    {
        private readonly StringBuilder _logger;
        private readonly CheckAllDocumentsStatusConfig _configuration;
        private readonly ActionWithoutDocumentContext _context;
        private readonly DocumentsManager _documentsManager;

        public WorkflowElementsHelper(StringBuilder logger, CheckAllDocumentsStatusConfig configuration, ActionWithoutDocumentContext context)
        {
            _logger = logger;
            _configuration = configuration;
            _context = context;
            _documentsManager = new DocumentsManager(context);
        }

        public async Task<List<EnvelopeInfo>> GetEnvelopesToCheckAsync()
        {
            _logger.AppendLine("Executing SQL query");
            var query = $"SELECT WFD_ID, {GetValidatedEnvelopeIdColumnName()} as 'GUID' from WFElements where WFD_STPID = {_configuration.Workflow.StepId}";
            var dt = await new SqlExecutionHelper(_context).GetDataTableForSqlCommandAsync(query);
            return dt.AsEnumerable()
                .Select(x => new EnvelopeInfo(x.Field<int>("WFD_ID"), x.Field<string>("GUID")))
                .Where(x => !string.IsNullOrWhiteSpace(x.EnvelopeGuid))
                .ToList();
        }

        private string GetValidatedEnvelopeIdColumnName()
        {
            var columnName = _configuration.Workflow.OperationFieldName?.Trim().Trim('[', ']');
            if (columnName == null || !Regex.IsMatch(columnName, @"^WFD_\w+$"))
                throw new Exception($"Invalid envelope ID field name: '{_configuration.Workflow.OperationFieldName}'. Enter the database column name of the form field, for example WFD_AttText1.");

            return columnName;
        }

        public async Task<bool> TryMoveElementAsync(EnvelopeInfo item, List<Envelope> envelopes)
        {
            _logger.AppendLine($"Processing envelope with id: {item.EnvelopeGuid}");
            try
            {
                var env = envelopes.FirstOrDefault(x => x.EnvelopeId == item.EnvelopeGuid);
                await MoveElementIfEnvelopeIsFinishedAsync(env, item);
                return true;
            }
            catch (Exception ex)
            {
                _logger.AppendLine($"Element {item.WfdId} could not be processed: {ex}");
                return false;
            }
        }

        private async Task MoveElementIfEnvelopeIsFinishedAsync(Envelope env, EnvelopeInfo item)
        {
            if (env == null)
            {
                _logger.AppendLine($"No status change of envelope {item.EnvelopeGuid} was found in the last {_configuration.EnvelopeLifetimeInDays} days, or such envelope does not exist.");
                return;
            }

            var pathId = GetPathIdForEnvelopeStatus(env.Status);
            if (pathId == null)
                return;

            _logger.AppendLine($"Envelope status: {env.Status}, moving element {item.WfdId} along path {pathId}");
            await MoveElementAlongPathAsync(item.WfdId, pathId.Value);
        }

        private int? GetPathIdForEnvelopeStatus(string status)
        {
            return status switch
            {
                "completed" => _configuration.Workflow.SuccessPathId,
                "declined" or "voided" => _configuration.Workflow.ErrorPathId,
                _ => null
            };
        }

        private async Task MoveElementAlongPathAsync(int wfdId, int pathId)
        {
            var doc = await _documentsManager.GetDocumentByIdWithAdminPrivilegesAsync(wfdId);
            var parms = new MoveDocumentToNextStepParams(doc, pathId);
            parms.SkipPermissionsCheck = true;
            parms.ForceCheckout = true;
            await _documentsManager.MoveDocumentToNextStepAsync(parms);
        }
    }
}
