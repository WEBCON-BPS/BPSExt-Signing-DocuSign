using WebCon.WorkFlow.SDK.Common;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration
{
    public class SendEnvelopeConfigurationBase : PluginConfiguration
    {
        [ConfigStudioTranslation("Ustawienia API DocuSign", "Więcej informacji: https://developers.docusign.com/platform/auth/jwt/", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "DocuSign API settings", Description = "More information: https://developers.docusign.com/platform/auth/jwt/")]
        public ApiConfigurationBase ApiSettings { get; set; }

        [ConfigStudioTranslation("Parametry wyjściowe", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Output parameters")]
        public SendDocumentOutputParameters OutputParameters { get; set; }

        [ConfigStudioTranslation("Wybór załączników", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Attachment selection")]
        public AttachmentSelection AttachmentSelection { get; set; }
    }


    public class AttachmentSelection
    {
        [ConfigStudioTranslation("Tryb wyboru", "Załączniki do podpisu można wybrać według identyfikatora kategorii i opcjonalnego wyrażenia regularnego albo za pomocą zapytania SQL", TranslationCulture.plPL)]
        [ConfigEditableEnum(DisplayName = "Selection mode",
            Description = "The attachments to sign can be selected by category ID and regex (optional) or by SQL query")]
        public AttachmentsChoosingOptions AttachmentsChoosingOption { get; set; }

        [ConfigStudioTranslation("Tryb kategorii", "Wybierz „Brak”, aby wybrać pliki bez kategorii, lub „Wszystkie”, aby wybrać wszystkie załączniki elementu", TranslationCulture.plPL)]
        [ConfigEditableEnum(DisplayName = "Category mode", Description = "Select None for files not associated with any category or All for attachment from the element")]
        public CategorySelectionOptions CategorySelectionOptions { get; set; }

        [ConfigStudioTranslation("Identyfikator kategorii", "Identyfikator kategorii załączników do podpisu albo wartość w formacie ID#Nazwa. Wymagane, gdy „Tryb kategorii” ma wartość „ID”", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Category ID",
            Description = "ID of the attachment category to be signed, or a value in the ID#Name format. Required if 'Category mode' is set to 'ID'")]
        public string GroupID { get; set; }

        [ConfigStudioTranslation("Wyrażenie regularne", "Wyrażenie regularne może służyć jako dodatkowy filtr załączników z wybranej kategorii", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Regex expression",
            Description = "Regular expression can be used as an additional filter for attachments from the selected category")]
        public string AttRegularExpression { get; set; }

        [ConfigStudioTranslation("Zapytanie SQL", "Zapytanie powinno zwracać listę identyfikatorów załączników z tabeli WFDataAttachmets. Przykład: Select [ATT_ID] from [WFDataAttachmets] Where [ATT_Name] = 'agreement.pdf' ", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "SQL query", Multiline = true, TagEvaluationMode = EvaluationMode.SQL,
            Description = "Query should return a list of attachments IDs from WFDataAttachmets table. Example: Select [ATT_ID] from [WFDataAttachmets] Where [ATT_Name] = 'agreement.pdf' ")]
        public string AttQuery { get; set; }
    }


    public class SignersList : IConfigEditableItemList
    {
        public int ItemListId { get; set; }

        [ConfigStudioTranslation("Imię i nazwisko", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "Name", IsRequired = true)]
        public int SignerNameColumnID { get; set; }

        [ConfigStudioTranslation("E-mail", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "E-mail", IsRequired = true)]
        public int SignerMailColumnID { get; set; }

        [ConfigStudioTranslation("Numer telefonu", "Wymagane tylko wtedy, gdy wybrano dodatkową weryfikację SMS", TranslationCulture.plPL)]
        [ConfigEditableItemListColumnID(DisplayName = "Phone Number",
            Description = "Required only if additional SMS verification is selected")]
        public int SignerPhoneNumberColumnID { get; set; }

    }

    public enum AttachmentsChoosingOptions
    {
        [ConfigStudioTranslation("Kategoria", TranslationCulture.plPL)]
        Category = 0,

        [ConfigStudioTranslation("Zapytanie SQL", TranslationCulture.plPL)]
        [ConfigStudioTranslation("SQL query", TranslationCulture.enUS)]
        SQL = 1
    }

    public enum CategorySelectionOptions
    {
        [ConfigStudioTranslation("ID", TranslationCulture.plPL)]
        ID = 0,

        [ConfigStudioTranslation("Wszystkie", TranslationCulture.plPL)]
        All = 1,

        [ConfigStudioTranslation("Brak", TranslationCulture.plPL)]
        None = 2
    }
}
