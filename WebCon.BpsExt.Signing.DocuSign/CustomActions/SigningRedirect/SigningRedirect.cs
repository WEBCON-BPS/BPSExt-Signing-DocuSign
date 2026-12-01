using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using System.Threading.Tasks;
using System;
using System.Text;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SigningRedirect
{
    public class SigningRedirect : CustomAction<SigningRedirectConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();

        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var signer = GetEmbeddedSignerFromForm(args.Context);
                var signingUrl = await CreateSigningUrlAsync(signer, args.Context);
                args.TransitionInfo.RedirectUrl(signingUrl);
            }
            catch (Exception ex)
            {
                _logger.AppendLine(ex.ToString());
                args.Message = ApiHelper.GetErrorMessage(ex);
                args.HasErrors = true;
            }
            finally
            {
                args.LogMessage = _logger.ToString();
                args.Context.PluginLogger.AppendInfo(_logger.ToString());
            }
        }

        private EmbededUserModel GetEmbeddedSignerFromForm(ActionContextInfo context)
        {
            return new EmbededUserModel()
            {
                Name = DataHelper.GetRequiredFieldValue(context, Configuration.EmbededUserNameFieldId),
                Mail = DataHelper.GetRequiredFieldValue(context, Configuration.EmbededUserMailFieldId),
                RecipientId = DataHelper.GetRequiredFieldValue(context, Configuration.EmbededRecipientIdFieldId),
                ClientUserId = DataHelper.GetRequiredFieldValue(context, Configuration.EmbededClientUserIdFieldId),
                EnvelopeId = DataHelper.GetRequiredFieldValue(context, Configuration.EnvelopeGUIDFieldId)
            };
        }

        private async Task<string> CreateSigningUrlAsync(EmbededUserModel signer, ActionContextInfo context)
        {
            _logger.AppendLine($"Creating signing URL for envelope: {signer.EnvelopeId}");
            var helper = ApiHelper.Create(Configuration.ApiSettings, context);
            var view = await helper.CreateRecipientViewAsync(signer, GetReturnUrl(context));
            return view.Url;
        }

        private string GetReturnUrl(ActionContextInfo context)
        {
            if (!Configuration.IsRelativeUrl)
                return Configuration.RedirectUrl;

            return new Uri(new Uri(context.BPSPortalUrl), Configuration.RedirectUrl).AbsoluteUri;
        }
    }

    public class EmbededUserModel
    {
        public string Name { get; set; }
        public string Mail { get; set; }
        public string RecipientId { get; set; }
        public string ClientUserId { get; set; }
        public string EnvelopeId { get; set; }
    }
}
