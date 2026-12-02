using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.CheckDocumentStatus
{
    public class CheckDocumentStatusConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API DocuSign", "Więcej informacji: https://developers.docusign.com/platform/auth/jwt/", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "DocuSign API settings", Description = "More information: https://developers.docusign.com/platform/auth/jwt/")]
        public ApiConfigurationBase ApiSettings { get; set; }

        [ConfigStudioTranslation("Parametry wejściowe", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Input parameters")]
        public InputParameters InputParameters { get; set; }

    }

    public class InputParameters
    {
        [ConfigStudioTranslation("Identyfikator koperty", "Wybierz atrybut tekstowy, w którym zapisano identyfikator koperty", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Envelope ID", IsRequired = true,
Description = "Select the text field where the envelope ID was saved")]
        public int EnvelopeFieldId { get; set; }

        [ConfigStudioTranslation("Zapisz status w atrybucie", "Wskaż atrybut formularza, w którym zostanie zapisany bieżący status dokumentu", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Copy Status to field", IsRequired = true,
            Description = "Specify a field on the form where current document status will be saved")]
        public int StatusFieldId { get; set; }
    }


}
