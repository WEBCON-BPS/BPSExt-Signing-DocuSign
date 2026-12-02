using DocuSign.eSign.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using DocuSign.eSign.Api;
using DocuSign.eSign.Client;
using System.IO;
using static DocuSign.eSign.Api.EnvelopesApi;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.SigningRedirect;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using System.Threading.Tasks;
using WebCon.WorkFlow.SDK.Common.Model;
using WebCon.WorkFlow.SDK.Tools.Data;
using WebCon.WorkFlow.SDK.Tools.Data.Model;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers
{
    internal class ApiHelper
    {
        private const int StatusChangesBatchSize = 100;
        private const string ConsentRequiredMessage = "DocuSign consent is required. Grant consent for the client ID used in the DocuSign connection. More information: https://developers.docusign.com/platform/auth/consent/";

        EnvelopesApi _client;
        string _accountId;

        private ApiHelper(EnvelopesApi client, string accountId)
        {
            _client = client;
            _accountId = accountId;
        }

        public static ApiHelper Create(ApiConfigurationBase config, BaseContext context)
        {
            var helper = new ConnectionsHelper(context);
            var connection = GetConnection(config.ConnectionId, helper);
            var provider = new EnvelopesApiProvider(connection, helper);
            var result = provider.CreateClient(config.UseProxy);
            return new ApiHelper(result.client, result.accountId);
        }

        public static string GetErrorMessage(Exception ex)
        {
            if (ex is ApiException && ex.Message?.Contains("consent_required") == true)
                return ConsentRequiredMessage;

            return ex.Message;
        }

        private static WebServiceConnection GetConnection(int? connectionId, ConnectionsHelper helper)
        {
            if(connectionId.HasValue)
                return helper.GetConnectionToWebService(new GetByConnectionParams(connectionId.Value));

            throw new Exception(@"No connection configuration.
From version 2025 configuration of connection was changed to standard BPS connection.
Integration Key -> Client ID
Impersonated User Guid -> User
Auth Server -> Authentication service URL
Private Key -> Client Secret
");
        }

        public async Task<EnvelopeSummary> SendEnvelopeAsync(EnvelopeDefinition envelope)
        {
            return await _client.CreateEnvelopeAsync(_accountId, envelope);
        }

        public async Task<Envelope> GetEnvelopeAsync(string envelopeId)
        {
            return await _client.GetEnvelopeAsync(_accountId, envelopeId);
        }

        public async Task<EnvelopeUpdateSummary> VoidEnvelopeAsync(string envelopeId)
        {
            var envelope = new Envelope()
            {
                Status = "voided",
                VoidedReason = "Deleted"
            };
            return await _client.UpdateAsync(_accountId, envelopeId, envelope);
        }

        public async Task<EnvelopeUpdateSummary> ResendEnvelopeAsync(string envelopeId)
        {
            var options = new UpdateOptions()
            {
                resendEnvelope = "true"
            };
            return await _client.UpdateAsync(_accountId, envelopeId, new Envelope(), options);
        }

        public async Task<List<DocumentFromEnvelope>> DownloadDocumentsAsync(string envelopeId)
        {
            var documents = await ListDocumentsAsync(envelopeId);
            var downloadedDocuments = new List<DocumentFromEnvelope>();
            foreach (var doc in documents.Where(x => x.DocumentId != "certificate"))
                downloadedDocuments.Add(await DownloadDocumentAsync(envelopeId, doc));

            return downloadedDocuments;
        }

        private async Task<List<EnvelopeDocument>> ListDocumentsAsync(string envelopeId)
        {
            var results = await _client.ListDocumentsAsync(_accountId, envelopeId);
            return results.EnvelopeDocuments;
        }

        private async Task<DocumentFromEnvelope> DownloadDocumentAsync(string envelopeId, EnvelopeDocument doc)
        {
            using var content = await _client.GetDocumentAsync(_accountId, envelopeId, doc.DocumentId);
            return new DocumentFromEnvelope()
            {
                DocumentContent = await ReadAllBytesAsync(content),
                Name = GetDownloadedFileName(doc),
                DocumentID = int.Parse(doc.DocumentId)
            };
        }

        private static async Task<byte[]> ReadAllBytesAsync(Stream stream)
        {
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }

        // DocuSign returns content and summary documents as PDF, and zip documents as a ZIP archive
        private static string GetDownloadedFileName(EnvelopeDocument doc)
        {
            if (doc.Type == "zip")
                return doc.Name + ".zip";

            if ((doc.Type == "content" || doc.Type == "summary") && !doc.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return Path.ChangeExtension(doc.Name, ".pdf");

            return doc.Name;
        }

        public async Task<List<Envelope>> ListStatusChangesAsync(List<string> envelopeIds, int envelopeLifetimeInDays)
        {
            var fromDate = DateTime.UtcNow.AddDays(-envelopeLifetimeInDays).ToString("yyyy-MM-ddTHH:mm:ssZ");
            var envelopes = new List<Envelope>();
            foreach (var batch in envelopeIds.Chunk(StatusChangesBatchSize))
                envelopes.AddRange(await ListStatusChangesBatchAsync(batch, fromDate));

            return envelopes;
        }

        private async Task<List<Envelope>> ListStatusChangesBatchAsync(string[] envelopeIds, string fromDate)
        {
            var options = new ListStatusChangesOptions()
            {
                envelopeIds = string.Join(",", envelopeIds),
                fromDate = fromDate,
                count = StatusChangesBatchSize.ToString()
            };
            var result = await _client.ListStatusChangesAsync(_accountId, options);
            return result.Envelopes ?? new List<Envelope>();
        }

        public async Task<ViewUrl> CreateRecipientViewAsync(EmbededUserModel embededUserInfo, string returnUrl)
        {
            var request = CreateRecipientViewRequest(embededUserInfo, returnUrl);
            return await _client.CreateRecipientViewAsync(_accountId, embededUserInfo.EnvelopeId, request);
        }

        private static RecipientViewRequest CreateRecipientViewRequest(EmbededUserModel embededUserInfo, string returnUrl)
        {
            return new RecipientViewRequest()
            {
                UserName = embededUserInfo.Name,
                Email = embededUserInfo.Mail,
                RecipientId = embededUserInfo.RecipientId,
                ClientUserId = embededUserInfo.ClientUserId,
                AuthenticationMethod = "email",
                ReturnUrl = returnUrl
            };
        }

        public class DocumentFromEnvelope
        {
            public byte[] DocumentContent { get; set; }
            public string Name { get; set; }
            public int DocumentID { get; set; }
        }
    }
}
