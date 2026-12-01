using WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers;
using System;
using System.Text;
using WebCon.WorkFlow.SDK.ActionPlugins;
using WebCon.WorkFlow.SDK.ActionPlugins.Model;
using System.Threading.Tasks;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.SendReminder
{
    public class SendReminder : CustomAction<SendReminderConfig>
    {
        readonly StringBuilder _logger = new StringBuilder();
        public override async Task RunAsync(RunCustomActionParams args)
        {
            try
            {
                var envelopeId = DataHelper.GetRequiredFieldValue(args.Context, Configuration.EnvelopeSettings.EnvelopeGUIDFieldId);
                await ResendEnvelopeAsync(envelopeId, args.Context);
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

        private async Task ResendEnvelopeAsync(string envelopeId, ActionContextInfo context)
        {
            _logger.AppendLine($"Sending reminder to recipients of envelope: {envelopeId}");
            var helper = ApiHelper.Create(Configuration.ApiSettings, context);
            await helper.ResendEnvelopeAsync(envelopeId);
        }
    }
}
