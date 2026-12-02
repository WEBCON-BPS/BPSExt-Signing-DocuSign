using DocuSign.eSign.Client;
using DocuSign.eSign.Client.Auth;
using System.Linq;
using System.Text;
using static DocuSign.eSign.Client.Auth.OAuth.UserInfo;
using WebCon.WorkFlow.SDK.Tools.Data.Model;
using DocuSign.eSign.Api;
using WebCon.WorkFlow.SDK.Tools.Data;

namespace WebCon.BpsExt.Signing.DocuSign.CustomActions.Helpers
{
    internal class EnvelopesApiProvider
    {
        private const int JwtExpiresInHours = 1;

        private readonly WebServiceConnection _connection;
        private ConnectionsHelper _connectionHelper;

        public EnvelopesApiProvider(WebServiceConnection connection, ConnectionsHelper connectionHelper)
        {
            _connection = connection;
            _connectionHelper = connectionHelper;
        }

        public (EnvelopesApi client, string accountId) CreateClient(bool useProxy)
        {
            var authClient = CreateDocuSignClient(_connection.AuthorizationServiceUrl, useProxy);
            var authToken = RequestAccessToken(authClient);
            var account = GetDefaultAccount(authClient, authToken);
            var apiClient = CreateAuthorizedApiClient(account, authToken, useProxy);
            return (new EnvelopesApi(apiClient), account.AccountId);
        }

        private DocuSignClient CreateDocuSignClient(string url, bool useProxy)
        {
            return new DocuSignClient(url, ProxyProvider.TryGetProxy(_connection.AuthorizationServiceUrl, useProxy, _connectionHelper));
        }

        private OAuth.OAuthToken RequestAccessToken(DocuSignClient authClient)
        {
            return authClient.RequestJWTUserToken(_connection.ClientID,
                            _connection.WebServiceUser,
                            _connection.AuthorizationServiceUrl,
                            Encoding.UTF8.GetBytes(_connection.ClientSecret),
                            JwtExpiresInHours);
        }

        private Account GetDefaultAccount(DocuSignClient authClient, OAuth.OAuthToken authToken)
        {
            authClient.SetOAuthBasePath(_connection.AuthorizationServiceUrl);
            var userInfo = authClient.GetUserInfo(authToken.access_token);
            return userInfo.Accounts?.FirstOrDefault(a => a.IsDefault == "true")
                ?? throw new System.Exception($"The DocuSign user '{_connection.WebServiceUser}' has no default account. Set a default account for this user in DocuSign.");
        }

        private DocuSignClient CreateAuthorizedApiClient(Account account, OAuth.OAuthToken authToken, bool useProxy)
        {
            var apiClient = CreateDocuSignClient(account.BaseUri + "/restapi", useProxy);
            apiClient.Configuration.DefaultHeader.Add("Authorization", $"Bearer {authToken.access_token}");
            return apiClient;
        }
    }
}
