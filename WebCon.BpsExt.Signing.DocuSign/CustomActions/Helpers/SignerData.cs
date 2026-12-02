namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers
{
    public class SignerData
    {
        public SignerData(string name, string mail, string phoneNumer)
        {
            Name = name;
            Mail = mail;
            PhoneNumber = phoneNumer;
        }

        public string Name { get; set; }
        public string Mail { get; set; }
        public string PhoneNumber { get; set; }
    }
}
