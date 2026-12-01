using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.CheckAllDocumentsStatus
{
    public class CheckAllDocumentsStatusConfig : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API DocuSign", "Więcej informacji: https://developers.docusign.com/platform/auth/jwt/", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "DocuSign API settings", Description = "More information: https://developers.docusign.com/platform/auth/jwt/")]
        public ApiConfigurationBase ApiSettings { get; set; }

        [ConfigStudioTranslation("Sekcja obiegu", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Workflow section")]
        public WorkflowConfig Workflow { get; set; }

        [ConfigStudioTranslation("Maksymalny czas wykonania w sekundach", TranslationCulture.plPL)]
        [ConfigEditableInteger(DisplayName = "Maximum execution time in seconds", DefaultValue = 120, IsRequired = true)]
        public int MaxExecutionTime { get; set; }

        [ConfigStudioTranslation("Maksymalny czas życia koperty w dniach", "Sprawdzane są tylko koperty, których status zmienił się w ciągu tej liczby dni", TranslationCulture.plPL)]
        [ConfigEditableInteger(DisplayName = "Maximum envelope lifetime in days", DefaultValue = 30, IsRequired = true,
            Description = "Only envelopes whose status changed within this number of days are checked")]
        public int EnvelopeLifetimeInDays { get; set; }
    }

    public class WorkflowConfig
    {
        [ConfigStudioTranslation("Identyfikator kroku", "Identyfikator kroku, w którym elementy czekają na podpis", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Step ID", IsRequired = true,
            Description = "ID of the step in which the instances wait for the signature")]
        public int StepId { get; set; }

        [ConfigStudioTranslation("Identyfikator ścieżki sukcesu", "Identyfikator ścieżki używanej, gdy koperta zostanie zakończona", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Success path ID", IsRequired = true,
            Description = "ID of the path used when the envelope is completed")]
        public int SuccessPathId { get; set; }

        [ConfigStudioTranslation("Identyfikator ścieżki błędu", "Identyfikator ścieżki używanej, gdy koperta zostanie odrzucona lub unieważniona", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Error path ID", IsRequired = true,
            Description = "ID of the path used when the envelope is declined or voided")]
        public int ErrorPathId { get; set; }

        [ConfigStudioTranslation("Nazwa atrybutu z identyfikatorem koperty", "Nazwa kolumny w bazie danych dla atrybutu formularza, w którym zapisano identyfikator koperty, np. WFD_AttText1", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Envelope ID field name", IsRequired = true,
            Description = "Database column name of the form field where the envelope ID is saved, for example WFD_AttText1")]
        public string OperationFieldName { get; set; }
    }


}
