using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration
{
    public class ApiConfigurationBase
    {
        [ConfigStudioTranslation("Połączenie z DocuSign", TranslationCulture.plPL)]
        [ConfigEditableConnectionID("Connection to DocuSign", IsRequired = true)]
        public int? ConnectionId { get; set; }

        [ConfigStudioTranslation("Użyj serwera proxy", TranslationCulture.plPL)]
        [ConfigEditableBool("Use proxy")]
        public bool UseProxy { get; set; }
    }
}
