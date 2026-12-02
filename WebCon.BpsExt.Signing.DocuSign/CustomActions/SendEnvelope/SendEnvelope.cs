using DocuSign.eSign.Model;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SendEnvelope
{
    public class SendEnvelope : CustomAction<SendEnvelopeConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();
        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var dataHelper = new DataHelper(_logger, args.Context);
                var documents = await dataHelper.GetDocumentsAsync(Configuration);
                var signers = dataHelper.GetSigners(Configuration);

                var envelope = CreateEnvelope();
                var sentDocumentsInfo = await AddDocumentsAndSignersAsync(envelope, documents, signers);
                var summary = await SendEnvelopeAsync(envelope, args.Context);
                await SaveEnvelopeInfoOnFormAsync(summary.EnvelopeId, sentDocumentsInfo, args.Context);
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

        private EnvelopeDefinition CreateEnvelope()
        {
            return new EnvelopeDefinition()
            {
                EnvelopeIdStamping = "true",
                EmailSubject = Configuration.MessageContent.MailSubject,
                EmailBlurb = Configuration.MessageContent.MailBody,
                Status = "Sent"
            };
        }

        private async Task<string> AddDocumentsAndSignersAsync(EnvelopeDefinition envelope, List<AttachmentData> documents, List<SignerData> signers)
        {
            var sendHelper = new EnvelopSendingHelper(_logger, Configuration.RecipientsSelection.UseSMS);
            return await sendHelper.CompleteEnvelopeDataAsync(envelope, documents, signers);
        }

        private async Task<EnvelopeSummary> SendEnvelopeAsync(EnvelopeDefinition envelope, ActionContextInfo context)
        {
            _logger.AppendLine("Sending envelope");
            var helper = ApiHelper.Create(Configuration.ApiSettings, context);
            return await helper.SendEnvelopeAsync(envelope);
        }

        private async Task SaveEnvelopeInfoOnFormAsync(string envelopeId, string sentDocumentsInfo, ActionContextInfo context)
        {
            await context.CurrentDocument.Fields.GetByID(Configuration.OutputParameters.EnvelopeFieldId).SetValueAsync(envelopeId);
            await context.CurrentDocument.Fields.GetByID(Configuration.OutputParameters.TechnicalFieldID).SetValueAsync(sentDocumentsInfo);
        }
    }
}
