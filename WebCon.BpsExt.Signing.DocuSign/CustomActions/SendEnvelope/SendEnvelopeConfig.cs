using WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SendEnvelope
{
    public class SendEnvelopeConfig : SendEnvelopeConfigurationBase
    {

        [ConfigStudioTranslation("Treść wiadomości", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Message content")]
        public MessageContent MessageContent { get; set; }

        [ConfigStudioTranslation("Wybór odbiorców", TranslationCulture.plPL)]
        [ConfigGroupBox(DisplayName = "Recipients selection")]
        public RecipientsSelection RecipientsSelection { get; set; }

    }

    public class RecipientsSelection
    {
        [ConfigStudioTranslation("Lista pozycji z podpisującymi", TranslationCulture.plPL)]
        [ConfigEditableItemList(DisplayName = "Signers Item List")]
        public SignersList SignersList { get; set; }

        [ConfigStudioTranslation("Dodatkowa weryfikacja SMS", "Zaznacz, jeśli wymagana jest dodatkowa weryfikacja", TranslationCulture.plPL)]
        [ConfigEditableBool(DisplayName = "Additional SMS verification",
Description = "Mark this field if additional verification should be required")]
        public bool UseSMS { get; set; }
    }
    public class MessageContent
    {
        [ConfigStudioTranslation("Temat", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Subject", IsRequired = true, Multiline = true)]
        public string MailSubject { get; set; }

        [ConfigStudioTranslation("Treść", "Maksymalnie 10000 znaków", TranslationCulture.plPL)]
        [ConfigEditableText(DisplayName = "Content", IsRequired = true, Multiline = true,
            Description = "Maximum 10000 characters")]
        public string MailBody { get; set; }
    }

}
