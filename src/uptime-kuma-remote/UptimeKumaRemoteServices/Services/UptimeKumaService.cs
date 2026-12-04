using Microsoft.AspNetCore.WebUtilities;
using UptimeKumaRemoteServices.Common;

namespace UptimeKumaRemoteServices.Services
{
    public class UptimeKumaService
    {
        public async Task NotifyKumaAsync(string pushUrl, bool isUp, string? message = null, long? pingMs = null)
        {
            var uri = BuildPushUri(pushUrl, isUp, message, pingMs);

            // Implement the logic to send the push request to Uptime Kuma here.
            await Task.CompletedTask;
        }

        public static void ValidatePushUrl(string pushUrl)
        {
            try
            {
                BuildPushUri(pushUrl, true);
            }
            catch (Exception ex) when (ex is UriFormatException or ArgumentException)
            {
                throw new MonitorValidationException($"Notification URL is invalid: {ex.Message}", ex);
            }
        }

        public static Uri BuildPushUri(string pushUrl, bool isUp, string? message = null, long? pingMs = null)
        {
            var uri = new Uri(pushUrl);
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException($"Push URL must use http or https: '{pushUrl}'.", nameof(pushUrl));
            }

            // Kuma issues push URLs with a query string already attached (?status=up&msg=OK&ping=),
            // so keep any extra parameters and overwrite the ones we own.
            var query = QueryHelpers.ParseQuery(uri.Query)
                .ToDictionary(p => p.Key, p => p.Value.ToString(), StringComparer.OrdinalIgnoreCase);

            query["status"] = isUp ? "up" : "down";
            query["msg"] = message ?? (isUp ? "OK" : "Failed");
            if (pingMs.HasValue)
            {
                query["ping"] = pingMs.Value.ToString();
            }
            else
            {
                query.Remove("ping");
            }

            var baseUrl = uri.GetLeftPart(UriPartial.Path);
            return new Uri(QueryHelpers.AddQueryString(baseUrl, query!));
        }
    }
}
