
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SmartRouteCampus.Services
{
    public class OneSignalService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OneSignalService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<(bool Success, string Details)>
            SendNotification(string title, string message)
        {
            string appId = _configuration["OneSignal:AppId"] ?? "";
            string apiKey = _configuration["OneSignal:RestApiKey"] ?? "";

            if (string.IsNullOrWhiteSpace(appId) ||
                string.IsNullOrWhiteSpace(apiKey))
            {
                return (false, "App ID or REST API Key is missing.");
            }

            var notification = new
            {
                app_id = appId,
                included_segments = new[] { "All" },
                headings = new { en = title },
                contents = new { en = message }
            };

            string json = JsonSerializer.Serialize(notification);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.onesignal.com/notifications");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Key", apiKey);

            request.Content = new StringContent(
                json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);

            string result = await response.Content.ReadAsStringAsync();

            return (
                response.IsSuccessStatusCode,
                $"HTTP {(int)response.StatusCode}: {result}"
            );
        }
    }
}