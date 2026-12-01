using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebCon.WorkFlow.SDK.ConfigAttributes;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Configuration
{
    public class SendDocumentOutputParameters
    {
        [ConfigStudioTranslation("Zapisz identyfikator koperty w atrybucie", "Wskaż atrybut tekstowy formularza, w którym zostanie zapisany identyfikator koperty", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Copy Envelope ID to field", IsRequired = true,
Description = "Specify a text field on the form where envelope ID will be saved")]
        public int EnvelopeFieldId { get; set; }

        [ConfigStudioTranslation("Zapisz identyfikatory wysłanych dokumentów w atrybucie", "Wskaż atrybut tekstowy formularza, w którym zostaną zapisane identyfikatory wysłanych dokumentów", TranslationCulture.plPL)]
        [ConfigEditableFormFieldID(DisplayName = "Copy sent document ID to field", IsRequired = true,
            Description = "Specify a text field on the form where external documents ID will be saved")]
        public int TechnicalFieldID { get; set; }

    }
}
