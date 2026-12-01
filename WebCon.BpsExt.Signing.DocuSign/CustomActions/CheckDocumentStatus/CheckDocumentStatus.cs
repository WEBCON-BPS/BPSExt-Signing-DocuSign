using System;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.CheckDocumentStatus
{
    public class CheckDocumentStatus : CustomAction<CheckDocumentStatusConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();
        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var envelopeId = DataHelper.GetRequiredFieldValue(args.Context, Configuration.InputParameters.EnvelopeFieldId);
                var status = await GetEnvelopeStatusAsync(envelopeId, args.Context);
                await SaveStatusOnFormAsync(status, args.Context);
            }
            catch (Exception ex)
            {
                _logger.AppendLine(ex.ToString());
                args.Message = ApiHelper.GetErrorMessage(ex);
                args.HasErrors = true;
            }
            finally
            {
                args.LogMessage = _logger.ToString();
                args.Context.PluginLogger.AppendInfo(_logger.ToString());
            }
        }

        private async Task<string> GetEnvelopeStatusAsync(string envelopeId, ActionContextInfo context)
        {
            _logger.AppendLine($"Downloading envelope: {envelopeId}");
            var helper = ApiHelper.Create(Configuration.ApiSettings, context);
            var envelope = await helper.GetEnvelopeAsync(envelopeId);
            return envelope.Status;
        }

        private async Task SaveStatusOnFormAsync(string status, ActionContextInfo context)
        {
            _logger.AppendLine($"Setting status field: {status}");
            await context.CurrentDocument.Fields.GetByID(Configuration.InputParameters.StatusFieldId).SetValueAsync(status);
        }
    }
}
