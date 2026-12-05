using Microsoft.AspNetCore.WebUtilities;
using UptimeKumaRemoteServices.Common;

namespace UptimeKumaRemoteServices.Services
{
    public class UptimeKumaService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<UptimeKumaService> _logger;

        public UptimeKumaService(HttpClient httpClient, ILogger<UptimeKumaService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // A failed push to the central Kuma instance shouldn't fail the local check that already ran,
        // so failures are logged rather than thrown.
        public async Task NotifyKumaAsync(string pushUrl, bool isUp, string? message = null, long? pingMs = null, CancellationToken cancellationToken = default)
        {
            var uri = BuildPushUri(pushUrl, isUp, message, pingMs);

            try
            {
                using var response = await _httpClient.GetAsync(uri, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Uptime Kuma push to {Uri} returned status {StatusCode}.", uri, (int)response.StatusCode);
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogWarning(ex, "Failed to push monitor status to Uptime Kuma at {Uri}.", uri);
            }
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
