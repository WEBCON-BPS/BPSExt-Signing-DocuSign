using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SendEnvelopeToEmbededSign
{
    public class SendEnvelopeToEmbededSignConfig : SendEnvelopeConfigurationBase
    {

        [ConfigStudioTranslation("Wybór odbiorcy", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Recipient selection")]
        public RecipientSelection RecipientSelection { get; set; }

        [ConfigStudioTranslation("Konfiguracja podpisu osadzonego", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Embedded signing configuration")]
        public EmbededSigningConfiguration EmbededSigningConfig { get; set; }

        [ConfigStudioTranslation("Temat wiadomości", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Message subject")]
        public MessageSubject MessageContent { get; set; }
    }

    public class MessageSubject
    {
        [ConfigStudioTranslation("Temat", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Subject", IsRequired = true, Multiline = true)]
        public string MessageSubjectContent { get; set; }
    }

    public class RecipientSelection
    {
        [ConfigStudioTranslation("Imię i nazwisko podpisującego", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Signer Name" ,IsRequired = true)]
        public string SignerName { get; set; }

        [ConfigStudioTranslation("E-mail podpisującego", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Signer Mail", IsRequired = true)]
        public string SignerMail { get; set; }

        [ConfigStudioTranslation("Numer telefonu podpisującego", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Signer phone number")]
        public string SignerPhoneNumber { get; set; }

        [ConfigStudioTranslation("Dodatkowa weryfikacja SMS", "Zaznacz, jeśli wymagana jest dodatkowa weryfikacja", TranslationCulture.plPL)]
        [ConfigEditableBool(DisplayName = "Additional SMS verification",
Description = "Mark this field if additional verification should be required")]
        public bool UseSMS { get; set; }
    }

    public class EmbededSigningConfiguration
    {

        [ConfigStudioTranslation("Atrybut na imię i nazwisko podpisującego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Field for signer name", IsRequired = true)]
        public int SignerNameFieldId { get; set; }

        [ConfigStudioTranslation("Atrybut na e-mail podpisującego", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Field for signer e-mail", IsRequired = true)]
        public int SignerMailFieldId { get; set; }

        [ConfigStudioTranslation("Atrybut na identyfikator odbiorcy", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Field for recipient id", IsRequired = true)]
        public int RecipientIdFieldId { get; set; }

        [ConfigStudioTranslation("Atrybut na Client User ID", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Field for client user id", IsRequired = true)]
        public int ClientUserIdFieldId { get; set; }
    }
}
