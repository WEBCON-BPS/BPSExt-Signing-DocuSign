using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SigningRedirect
{
    public class SigningRedirectConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API DocuSign", "Więcej informacji: https://developers.docusign.com/platform/auth/jwt/", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "DocuSign API settings", Description = "More information: https://developers.docusign.com/platform/auth/jwt/")]
        public ApiConfigurationBase ApiSettings { get; set; }

        [ConfigStudioTranslation("Adres URL formularza", "Domyślnie akcja oczekuje bezwzględnego adresu URL. Aby użyć względnego adresu URL, zaznacz opcję „Względny adres URL”; adres bazowy WEBCON zostanie wtedy dodany do wskazanego adresu URL.", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Url to the form", IsRequired = true, Description = "By default, the action expects an absolute URL. To use a relative URL, select the “relative URL” option; the WEBCON base URL will then be appended to the specified URL.")]
        public string RedirectUrl { get; set; }

        [ConfigStudioTranslation("Względny adres URL", "Jeśli zaznaczono, adres bazowy WEBCON zostanie dodany do wskazanego adresu URL.", TranslationCulture.plPL)]
        [ConfigEditableBool(DisplayName = "Relative URL", Description = "If selected, the WEBCON base URL will be appended to the specified URL.")]
        public bool IsRelativeUrl { get; set; }

        [ConfigStudioTranslation("Identyfikator koperty (GUID)", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Envelope GUID", IsRequired = true)]
        public int EnvelopeGUIDFieldId { get; set; }

        [ConfigStudioTranslation("Imię i nazwisko podpisującego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Embedded user name", IsRequired = true)]
        public int EmbededUserNameFieldId { get; set; }

        [ConfigStudioTranslation("E-mail podpisującego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Embedded user e-mail", IsRequired = true)]
        public int EmbededUserMailFieldId { get; set; }

        [ConfigStudioTranslation("Identyfikator odbiorcy podpisującego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Embedded user recipient id", IsRequired = true)]
        public int EmbededRecipientIdFieldId { get; set; }

        [ConfigStudioTranslation("Client User ID podpisującego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Embedded user client user id", IsRequired = true)]
        public int EmbededClientUserIdFieldId { get; set; }
    }
}
