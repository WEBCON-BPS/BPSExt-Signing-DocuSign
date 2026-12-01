using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.SendEnvelopeToEmbededSign;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.SendEnvelope;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using WebCon.WorkFlow.SDK.Documents.Model.ItemLists;
using WebCon.WorkFlow.SDK.Tools.Other;
using WebCon.WorkFlow.SDK.Tools.Data;
using WebCon.WorkFlow.SDK.Documents;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers
{
    public class DataHelper
    {
        StringBuilder _logger;
        ActionContextInfo Context;
        public DataHelper(StringBuilder logger, ActionContextInfo context)
        {
            _logger = logger;
            Context = context;
        }

        public List<SignerData> GetSigners(SendEnvelopeConfig Configuration)
        {
            _logger.AppendLine("Downloading signers");
            var signersList = Configuration.RecipientsSelection.SignersList;
            return Context.CurrentDocument.ItemsLists.GetByID(signersList.ItemListId).Rows
                .Select(row => CreateSignerFromRow(row, signersList))
                .ToList();
        }

        private static SignerData CreateSignerFromRow(ItemRowData row, SignersList signersList)
        {
            var name = TextHelper.GetPairName(GetCellText(row, signersList.SignerNameColumnID));
            var mail = GetCellText(row, signersList.SignerMailColumnID);
            var phoneNumber = signersList.SignerPhoneNumberColumnID > 0 ? GetCellText(row, signersList.SignerPhoneNumberColumnID) : null;
            return new SignerData(name, mail, phoneNumber);
        }

        private static string GetCellText(ItemRowData row, int columnId)
        {
            return row.Cells.GetByID(columnId).GetValue()?.ToString();
        }

        public List<SignerData> GetEmbededSigner(SendEnvelopeToEmbededSignConfig config)
        {
            return new List<SignerData>()
            {
                new SignerData(config.RecipientSelection.SignerName,
                config.RecipientSelection.SignerMail,
                config.RecipientSelection.SignerPhoneNumber)
            };
        }

        public async Task<List<AttachmentData>> GetDocumentsAsync(SendEnvelopeConfigurationBase configuration)
        {
            if (configuration.AttachmentSelection.AttachmentsChoosingOption == AttachmentsChoosingOptions.Category)
                return GetAttachmentsByCategory(configuration);

            return await GetAttachmentsBySqlQueryAsync(configuration);
        }

        private List<AttachmentData> GetAttachmentsByCategory(SendEnvelopeConfigurationBase configuration)
        {
            _logger.AppendLine("Downloading attachments by category");
            return Context.CurrentDocument.Attachments
                .Where(att => MatchesCategory(att, configuration) && MatchesFileNameFilter(att, configuration))
                .ToList();
        }

        private static bool MatchesCategory(AttachmentData att, SendEnvelopeConfigurationBase configuration)
        {
            return configuration.AttachmentSelection.CategorySelectionOptions switch
            {
                CategorySelectionOptions.None => att.FileGroup == null,
                CategorySelectionOptions.All => true,
                _ => att?.FileGroup?.ID == TextHelper.GetPairId(configuration.AttachmentSelection.GroupID)
            };
        }

        private static bool MatchesFileNameFilter(AttachmentData att, SendEnvelopeConfigurationBase configuration)
        {
            var pattern = configuration.AttachmentSelection.AttRegularExpression;
            return string.IsNullOrEmpty(pattern) || Regex.IsMatch(att.FileName, pattern);
        }

        private async Task<List<AttachmentData>> GetAttachmentsBySqlQueryAsync(SendEnvelopeConfigurationBase configuration)
        {
            _logger.AppendLine("Downloading attachments by SQL query");
            var attIDs = await new SqlExecutionHelper(Context).GetDataTableForSqlCommandAsync(configuration.AttachmentSelection.AttQuery);
            var manager = new DocumentAttachmentsManager(Context);
            var attachments = new List<AttachmentData>();
            foreach (DataRow row in attIDs.Rows)
                attachments.Add(await manager.GetAttachmentAsync(row.Field<int>(0)));

            return attachments;
        }

        public static string GetRequiredFieldValue(ActionContextInfo context, int fieldId)
        {
            var field = context.CurrentDocument.Fields.GetByID(fieldId);
            var value = field.GetValue()?.ToString();
            if (string.IsNullOrWhiteSpace(value))
                throw new System.Exception($"The form field {field.DisplayName} is empty.");

            return value;
        }
    }
}
