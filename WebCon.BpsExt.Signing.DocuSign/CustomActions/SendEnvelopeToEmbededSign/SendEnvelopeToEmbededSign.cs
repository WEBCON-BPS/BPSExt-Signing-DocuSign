using System;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using DocuSign.eSign.Model;
using System.Text;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SendEnvelopeToEmbededSign
{
    public class SendEnvelopeToEmbededSign : CustomAction<SendEnvelopeToEmbededSignConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();
        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var dataHelper = new DataHelper(_logger, args.Context);
                var documents = await dataHelper.GetDocumentsAsync(Configuration);
                var signers = dataHelper.GetEmbededSigner(Configuration);

                var envelope = CreateEnvelope();
                var sentDocumentsInfo = await AddDocumentsAndSignersAsync(envelope, documents, signers);
                var signer = AssignClientUserIdToSigner(envelope);
                var summary = await SendEnvelopeAsync(envelope, args.Context);
                await SaveEnvelopeInfoOnFormAsync(summary.EnvelopeId, sentDocumentsInfo, args.Context);
                await SaveSignerInfoOnFormAsync(signer, args.Context);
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
                Status = "Sent",
                EmailSubject = Configuration.MessageContent.MessageSubjectContent
            };
        }

        private async Task<string> AddDocumentsAndSignersAsync(EnvelopeDefinition envelope, List<AttachmentData> documents, List<SignerData> signers)
        {
            var sendHelper = new EnvelopSendingHelper(_logger, Configuration.RecipientSelection.UseSMS);
            return await sendHelper.CompleteEnvelopeDataAsync(envelope, documents, signers);
        }

        private static Signer AssignClientUserIdToSigner(EnvelopeDefinition envelope)
        {
            var signer = envelope.CompositeTemplates.First().InlineTemplates.First().Recipients.Signers.First();
            signer.ClientUserId = Guid.NewGuid().ToString();
            return signer;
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

        private async Task SaveSignerInfoOnFormAsync(Signer signer, ActionContextInfo context)
        {
            await context.CurrentDocument.Fields.GetByID(Configuration.EmbededSigningConfig.SignerNameFieldId).SetValueAsync(signer.Name);
            await context.CurrentDocument.Fields.GetByID(Configuration.EmbededSigningConfig.SignerMailFieldId).SetValueAsync(signer.Email);
            await context.CurrentDocument.Fields.GetByID(Configuration.EmbededSigningConfig.RecipientIdFieldId).SetValueAsync(signer.RecipientId);
            await context.CurrentDocument.Fields.GetByID(Configuration.EmbededSigningConfig.ClientUserIdFieldId).SetValueAsync(signer.ClientUserId);
        }
    }
}
