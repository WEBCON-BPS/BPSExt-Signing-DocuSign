using DocuSign.eSign.Model;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using System.Diagnostics;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.CheckAllDocumentsStatus
{
    public class CheckAllDocumentsStatus : CustomAction<CheckAllDocumentsStatusConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();

        public override ExecutionType ActionExecutionType { get => ExecutionType.AfterTransaction; }
        public override async Task RunWithoutDocumentContextAsync(RunCustomActionWithoutContextParams args)
        {
            try
            {
                var timer = Stopwatch.StartNew();
                var elementsHelper = new WorkflowElementsHelper(_logger, Configuration, args.Context);
                var envelopesToCheck = await elementsHelper.GetEnvelopesToCheckAsync();
                var envelopes = await DownloadEnvelopesStatusAsync(envelopesToCheck, args.Context);
                var failedCount = await MoveElementsByEnvelopeStatusAsync(envelopes, envelopesToCheck, timer, elementsHelper);
                ReportFailedElements(failedCount, args);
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

        private async Task<List<Envelope>> DownloadEnvelopesStatusAsync(List<EnvelopeInfo> envelopesToCheck, ActionWithoutDocumentContext context)
        {
            if (envelopesToCheck.Count == 0)
            {
                _logger.AppendLine("No envelopes to check");
                return new List<Envelope>();
            }

            var envelopeIds = envelopesToCheck.Select(x => x.EnvelopeGuid).Distinct().ToList();
            var helper = ApiHelper.Create(Configuration.ApiSettings, context);
            return await helper.ListStatusChangesAsync(envelopeIds, Configuration.EnvelopeLifetimeInDays);
        }

        private async Task<int> MoveElementsByEnvelopeStatusAsync(List<Envelope> envelopes, List<EnvelopeInfo> envelopesToCheck, Stopwatch timer, WorkflowElementsHelper elementsHelper)
        {
            var failedCount = 0;
            foreach (var item in envelopesToCheck)
            {
                if (IsExecutionTimeExceeded(timer))
                    break;

                if (!await elementsHelper.TryMoveElementAsync(item, envelopes))
                    failedCount++;
            }
            return failedCount;
        }

        private bool IsExecutionTimeExceeded(Stopwatch timer)
        {
            if (timer.Elapsed <= TimeSpan.FromSeconds(Configuration.MaxExecutionTime))
                return false;

            _logger.AppendLine("Maximum execution time is exceeded, the action will be terminated");
            return true;
        }

        private static void ReportFailedElements(int failedCount, RunCustomActionWithoutContextParams args)
        {
            if (failedCount == 0)
                return;

            args.Message = $"{failedCount} element(s) could not be processed. See the log for details.";
            args.HasErrors = true;
        }
    }
}
