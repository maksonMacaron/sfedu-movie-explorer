using MovieExplorer.Models;
using System;
using System.Configuration;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace MovieExplorer.Api
{
    public class OmdbApiClient
    {
        private static readonly HttpClient _httpClient = new();
        private readonly string _apiKey;

        public OmdbApiClient()
        {
            _apiKey = ConfigurationManager.AppSettings["OmdbApiKey"]
                      ?? throw new Exception("OMDb API key not found in App.config");
        }

        public async Task<OmdbSearchResponse> SearchAsync(
            string query,
            string? type = null,   // "movie" | "series" | null
            int? year = null,      // 2005
            int page = 1           // 1..100 (OMDb возвращает по 10 на страницу)
        )
        {
            if (string.IsNullOrWhiteSpace(query))
                return new OmdbSearchResponse { Response = "False", Error = "Query is empty." };

            if (page < 1) page = 1;

            var url =
                $"https://www.omdbapi.com/?" +
                $"apikey={Uri.EscapeDataString(_apiKey)}" +
                $"&s={Uri.EscapeDataString(query.Trim())}" +
                $"&page={page}";

            // type optional
            if (!string.IsNullOrWhiteSpace(type))
                url += $"&type={Uri.EscapeDataString(type)}";

            // year optional
            if (year.HasValue)
                url += $"&y={year.Value}";

            var json = await _httpClient.GetStringAsync(url);

            var resp = JsonSerializer.Deserialize<OmdbSearchResponse>(json);
            return resp ?? new OmdbSearchResponse { Response = "False", Error = "Invalid JSON" };
        }

        public async Task<OmdbDetailsResponse> GetDetailsAsync(string imdbId)
        {
            if (string.IsNullOrWhiteSpace(imdbId))
                return new OmdbDetailsResponse { Response = "False", Error = "imdbId is empty." };

            var url =
                $"https://www.omdbapi.com/?" +
                $"apikey={Uri.EscapeDataString(_apiKey)}" +
                $"&i={Uri.EscapeDataString(imdbId)}" +
                $"&plot=full";

            var json = await _httpClient.GetStringAsync(url);

            var resp = JsonSerializer.Deserialize<OmdbDetailsResponse>(json);
            return resp ?? new OmdbDetailsResponse { Response = "False", Error = "Invalid JSON" };
        }
    }
}
