using DocuSign.eSign.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers
{
    public class EnvelopSendingHelper
    {
        private readonly StringBuilder _logger;
        private bool UseSms;

        public EnvelopSendingHelper(StringBuilder logger, bool useSms)
        {
            _logger = logger;
            UseSms = useSms;
        }

        public async Task<string> CompleteEnvelopeDataAsync(EnvelopeDefinition env, List<AttachmentData> attachments, List<SignerData> signers)
        {
            var documents = await CreateDocumentsAsync(attachments);
            var recipients = CreateRecipients(signers);
            env.CompositeTemplates = CreateCompositeTemplates(documents, recipients);
            _logger.AppendLine("Envelope data completed");
            // Format "<attachment ID>#<DocuSign document ID>;", read back by DownloadDocuments to overwrite the original attachments
            return string.Concat(attachments.Select((attachment, i) => $"{attachment.ID}#{GetDocumentId(i)};"));
        }

        private async Task<List<Document>> CreateDocumentsAsync(List<AttachmentData> attachments)
        {
            _logger.AppendLine("Adding documents to Envelope");
            var documents = new List<Document>();
            for (var i = 0; i < attachments.Count; i++)
                documents.Add(await CreateDocumentAsync(attachments[i], GetDocumentId(i)));

            return documents;
        }

        private static async Task<Document> CreateDocumentAsync(AttachmentData attachment, string documentId)
        {
            var content = await attachment.GetContentAsync();
            return new Document()
            {
                DocumentBase64 = Convert.ToBase64String(content),
                DocumentId = documentId,
                FileExtension = Path.GetExtension(attachment.FileName),
                Name = attachment.FileName,
                TransformPdfFields = true.ToString()
            };
        }

        private Recipients CreateRecipients(List<SignerData> signersData)
        {
            _logger.AppendLine("Adding signers to Envelope");
            return new Recipients()
            {
                Signers = signersData.Select((signerData, i) => CreateSigner(signerData, i + 1)).ToList()
            };
        }

        private Signer CreateSigner(SignerData signerData, int recipientId)
        {
            var signer = new Signer()
            {
                Name = signerData.Name,
                Email = signerData.Mail,
                Status = "Created",
                DeliveryMethod = "Email",
                RecipientId = recipientId.ToString(),
                RequireIdLookup = "false",
            };

            if (UseSms && !string.IsNullOrEmpty(signerData.PhoneNumber))
                AddSmsAuthentication(signer, signerData.PhoneNumber);

            return signer;
        }

        private static void AddSmsAuthentication(Signer signer, string phoneNumber)
        {
            signer.RequireIdLookup = "true";
            signer.IdCheckConfigurationName = "SMS Auth $";
            signer.SmsAuthentication = new RecipientSMSAuthentication()
            {
                SenderProvidedNumbers = new List<string>() { phoneNumber }
            };
        }

        private static List<CompositeTemplate> CreateCompositeTemplates(List<Document> documents, Recipients recipients)
        {
            return new List<CompositeTemplate>()
            {
                new CompositeTemplate()
                {
                    InlineTemplates = new List<InlineTemplate>()
                    {
                        new InlineTemplate()
                        {
                            Sequence = "1",
                            Recipients = recipients,
                            Documents = documents
                        }
                    }
                }
            };
        }

        private static string GetDocumentId(int attachmentIndex)
        {
            return (attachmentIndex + 1).ToString();
        }
    }
}
