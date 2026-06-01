using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace ContactManagementApp.WebUI.Services
{

    public class GeocodingService : IGeocodingService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string? _apiKey;

        public GeocodingService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _apiKey = configuration["Geocoding:ApiKey"];
        }

        public async Task<(double Latitude, double Longitude)?> GetCoordinatesAsync(string address, string city)
        {
            if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey == "")
                return null;

            if (string.IsNullOrWhiteSpace(address) && string.IsNullOrWhiteSpace(city))
                return null;

            var query = $"{address} {city}".Trim();
            var requestUrl = $"https://geocode.maps.co/search?q={Uri.EscapeDataString(query)}&api_key={_apiKey}";

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ContactManagementApp/1.0");
                var response = await client.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var results = JsonSerializer.Deserialize<JsonElement>(json);

                    if (results.ValueKind == JsonValueKind.Array && results.GetArrayLength() > 0)
                    {
                        var firstResult = results[0];
                        if (firstResult.TryGetProperty("lat", out var latProp) && firstResult.TryGetProperty("lon", out var lonProp))
                        {
                            if (double.TryParse(latProp.GetString(), System.Globalization.CultureInfo.InvariantCulture, out var lat) &&
                                double.TryParse(lonProp.GetString(), System.Globalization.CultureInfo.InvariantCulture, out var lon))
                            {
                                return (lat, lon);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return null;
        }
    }
}