using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.DownloadDocuments
{
    public class DownloadDocumentsConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API DocuSign", "Więcej informacji: https://developers.docusign.com/platform/auth/jwt/", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "DocuSign API settings", Description = "More information: https://developers.docusign.com/platform/auth/jwt/")]
        public ApiConfigurationBase ApiSettings { get; set; }

        [ConfigStudioTranslation("Ustawienia dokumentów", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Document settings")]
        public DocumentSettings DocumentSettings { get; set; }

        [ConfigStudioTranslation("Parametry wyjściowe", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Output parameters")]
        public Output Output { get; set; }

    }


    public class DocumentSettings
    {
        [ConfigStudioTranslation("Identyfikator koperty", "Wybierz atrybut tekstowy, w którym zapisano identyfikator koperty.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Envelope ID", IsRequired = true,
            Description = "Select the text field where the Envelope ID was saved.")]
        public int EnvelopeGUIDFieldId { get; set; }

        [ConfigStudioTranslation("Identyfikatory wysłanych dokumentów", "Wybierz atrybut tekstowy, w którym zapisano identyfikatory wysłanych dokumentów", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Sent Document ID", IsRequired = true,
    Description = "Select the text field where the Sent Documents ID was saved")]
        public int TechnicalFieldID { get; set; }
    }

    public class Output
    {
        [ConfigStudioTranslation("Kategoria", "Kategoria załączników, do której zostaną pobrane podpisane dokumenty.", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Category", Description = "Attachment category where the signed documents will be downloaded.")]
        public string GroupName { get; set; }

        [ConfigStudioTranslation("Sufiks", @"Sufiks dodawany do nazwy pobranego pliku.
Gdy to pole jest puste, załącznik zostanie nadpisany (jeśli na formularzu istnieje załącznik o wybranym identyfikatorze dokumentu).", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Suffix", DefaultText = "_sign",
    Description = @"Suffix that will be added to the name of the downloaded file.
When this field is empty then the attachment will be overwritten (if the attachment with the selected Document ID exists on the form).")]
        public string Suffix { get; set; }
    }
}
