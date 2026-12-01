using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.DeleteEnvelope
{
    public class DeleteEnvelopeConfig : PluginConfiguration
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
        [ConfigStudioTranslation("Identyfikator koperty", "Wybierz atrybut tekstowy, w którym zapisano identyfikator koperty.", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Envelope ID",
            Description = "Select the text field where the Envelope ID was saved.", IsRequired = true)]
        public int EnvelopeGUIDFieldId { get; set; }
    }
}
