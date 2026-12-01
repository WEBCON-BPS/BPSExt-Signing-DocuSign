using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.DownloadDocuments
{
    public class DownloadDocuments : CustomAction<DownloadDocumentsConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();
        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var envelopeId = DataHelper.GetRequiredFieldValue(args.Context, Configuration.DocumentSettings.EnvelopeGUIDFieldId);
                var documents = await DownloadSignedDocumentsAsync(envelopeId, args.Context);
                await new AttachmentsHelper(Configuration, args.Context).SaveDocumentsAsAttachmentsAsync(documents);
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

        private async Task<List<ApiHelper.DocumentFromEnvelope>> DownloadSignedDocumentsAsync(string envelopeId, ActionContextInfo context)
        {
            _logger.AppendLine($"Downloading documents for envelope : {envelopeId}");
            var helper = ApiHelper.Create(Configuration.ApiSettings, context);
            return await helper.DownloadDocumentsAsync(envelopeId);
        }
    }
}
