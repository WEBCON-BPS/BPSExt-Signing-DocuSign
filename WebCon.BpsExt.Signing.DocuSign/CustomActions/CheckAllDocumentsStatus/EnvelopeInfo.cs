namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.CheckAllDocumentsStatus
{
    class EnvelopeInfo
    {
        public int WfdId { get; set; }
        public string EnvelopeGuid { get; set; }

        public EnvelopeInfo(int wfdId, string envelopeGuid)
        {
            WfdId = wfdId;
            EnvelopeGuid = envelopeGuid;
        }
    }
}
