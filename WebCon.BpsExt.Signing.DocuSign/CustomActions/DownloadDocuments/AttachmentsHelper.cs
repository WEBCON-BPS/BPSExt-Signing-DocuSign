using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using WebCon.WorkFlow.SDK.Documents;
using WebCon.WorkFlow.SDK.Documents.Model.Attachments;
using WebCon.WorkFlow.SDK.Tools.Other;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.DownloadDocuments
{
    internal class AttachmentsHelper
    {
        private readonly DownloadDocumentsConfig _configuration;
        private readonly ActionContextInfo _context;
        private readonly DocumentAttachmentsManager _attachmentsManager;

        public AttachmentsHelper(DownloadDocumentsConfig configuration, ActionContextInfo context)
        {
            _configuration = configuration;
            _context = context;
            _attachmentsManager = new DocumentAttachmentsManager(context);
        }

        public async Task SaveDocumentsAsAttachmentsAsync(List<ApiHelper.DocumentFromEnvelope> documents)
        {
            var sentDocumentsInfo = _context.CurrentDocument.Fields.GetByID(_configuration.DocumentSettings.TechnicalFieldID).GetValue()?.ToString()?.Split(';') ?? Array.Empty<string>();
            foreach (var doc in documents)
            {
                var attachmentId = FindAttachmentIdOfSentDocument(sentDocumentsInfo, doc.DocumentID);
                if (string.IsNullOrEmpty(_configuration.Output.Suffix) && !string.IsNullOrEmpty(attachmentId))
                    await OverwriteAttachmentAsync(int.Parse(attachmentId), doc);
                else
                    await AddNewAttachmentAsync(doc);
            }
        }

        private static string FindAttachmentIdOfSentDocument(string[] sentDocumentsInfo, int documentId)
        {
            return sentDocumentsInfo
                .Where(x => TextHelper.GetPairName(x) == documentId.ToString())
                .Select(x => TextHelper.GetPairId(x))
                .FirstOrDefault();
        }

        private async Task OverwriteAttachmentAsync(int attachmentId, ApiHelper.DocumentFromEnvelope doc)
        {
            var att = await _context.CurrentDocument.Attachments.GetByIDAsync(attachmentId);
            att.SetContent(doc.DocumentContent);
            EnsurePdfExtension(att);
            await SetConfiguredCategoryAsync(att);
        }

        private async Task AddNewAttachmentAsync(ApiHelper.DocumentFromEnvelope doc)
        {
            var fileName = $"{Path.GetFileNameWithoutExtension(doc.Name)}{_configuration.Output.Suffix}{Path.GetExtension(doc.Name)}";
            var att = await _attachmentsManager.GetNewAttachmentAsync(fileName, doc.DocumentContent);
            await SetConfiguredCategoryAsync(att);
            await _context.CurrentDocument.Attachments.AddNewAsync(att);
        }

        // DocuSign always returns signed documents as PDF
        private static void EnsurePdfExtension(NewAttachmentData att)
        {
            if (!att.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                att.FileName = Path.ChangeExtension(att.FileName, ".pdf");
        }

        private async Task SetConfiguredCategoryAsync(NewAttachmentData att)
        {
            var category = _configuration.Output.GroupName;
            if (string.IsNullOrEmpty(category))
                return;

            if (category.Contains("#"))
            {
                att.FileGroup = new AttachmentsGroup(TextHelper.GetPairId(category), TextHelper.GetPairName(category));
                return;
            }

            var fileGroup = await att.ResolveAsync(category);
            att.FileGroup = fileGroup ?? new AttachmentsGroup(category);
        }
    }
}
