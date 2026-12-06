using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Services;
using Google.Apis.Util.Store;

public static class GmailAuth
{
    public static async Task<GmailService> CreateServiceAsync()
    {
        UserCredential credential;

        using (var stream = new FileStream(
                   "credentials.json",
                   FileMode.Open,
                   FileAccess.Read))
        {
            credential =
                await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    new[] { GmailService.Scope.GmailReadonly },
                    "user",
                    CancellationToken.None,
                    new FileDataStore("token", true));
        }

        return new GmailService(
            new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "Gmail Poll Service"
            });
    }
}