using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using StarWars.Application.Starships.DTOs;
using StarWars.Application.Starships.Interfaces;

namespace StarWars.Infrastructure.Starships.External;

/// <summary>
/// HTTP client for fetching starship data from swapi.tech
/// </summary>
public class StarWarsApiClient : IStarWarsApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StarWarsApiClient> _logger;
    private const string BaseUrl = "https://swapi.tech/api";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public StarWarsApiClient(HttpClient httpClient, ILogger<StarWarsApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<IEnumerable<StarshipDto>> GetAllStarshipsAsync()
    {
        var allStarships = new List<StarshipDto>();
        var currentPage = 1;
        var hasNextPage = true;

        while (hasNextPage)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/starships?page={currentPage}&limit=10");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<StarshipsListResponse>(content, JsonOptions);

                if (apiResponse?.Results == null || apiResponse.Results.Count == 0)
                {
                    hasNextPage = false;
                    continue;
                }

                // Fetch details for each starship (the list endpoint only returns basic info)
                foreach (var starshipRef in apiResponse.Results)
                {
                    try
                    {
                        var starship = await GetStarshipByIdAsync(starshipRef.Uid);
                        if (starship != null)
                        {
                            allStarships.Add(starship);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to fetch starship details for UID: {Uid}", starshipRef.Uid);
                    }
                }

                // Check if there are more pages
                hasNextPage = apiResponse.Results.Count == 10; // If we got 10 results, there might be more
                currentPage++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching starships page {Page}", currentPage);
                hasNextPage = false;
            }
        }

        return allStarships;
    }

    public async Task<StarshipDto?> GetStarshipByIdAsync(string uid)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/starships/{uid}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<StarshipDetailResponse>(content, JsonOptions);

            if (apiResponse?.Result?.Properties == null)
            {
                return null;
            }

            return new StarshipDto
            {
                Uid = apiResponse.Result.Uid ?? uid,
                Name = apiResponse.Result.Properties.Name ?? string.Empty,
                Model = apiResponse.Result.Properties.Model ?? string.Empty,
                Manufacturer = apiResponse.Result.Properties.Manufacturer ?? string.Empty,
                CostInCredits = apiResponse.Result.Properties.CostInCredits ?? "unknown",
                Length = apiResponse.Result.Properties.Length ?? "unknown",
                MaxAtmospheringSpeed = apiResponse.Result.Properties.MaxAtmospheringSpeed ?? "unknown",
                Crew = apiResponse.Result.Properties.Crew ?? "unknown",
                Passengers = apiResponse.Result.Properties.Passengers ?? "unknown",
                CargoCapacity = apiResponse.Result.Properties.CargoCapacity ?? "unknown",
                Consumables = apiResponse.Result.Properties.Consumables ?? "unknown",
                HyperdriveRating = apiResponse.Result.Properties.HyperdriveRating ?? "unknown",
                MGLT = apiResponse.Result.Properties.MGLT ?? "unknown",
                StarshipClass = apiResponse.Result.Properties.StarshipClass ?? "unknown"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching starship with UID: {Uid}", uid);
            return null;
        }
    }

    // API Response Models
    private class StarshipsListResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("total_records")]
        public int TotalRecords { get; set; }

        [JsonPropertyName("total_pages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("previous")]
        public string? Previous { get; set; }

        [JsonPropertyName("next")]
        public string? Next { get; set; }

        [JsonPropertyName("results")]
        public List<StarshipReference> Results { get; set; } = new();
    }

    private class StarshipReference
    {
        [JsonPropertyName("uid")]
        public string Uid { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;
    }

    private class StarshipDetailResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("result")]
        public StarshipResult? Result { get; set; }
    }

    private class StarshipResult
    {
        [JsonPropertyName("properties")]
        public StarshipProperties? Properties { get; set; }

        [JsonPropertyName("uid")]
        public string? Uid { get; set; }
    }

    private class StarshipProperties
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("manufacturer")]
        public string? Manufacturer { get; set; }

        [JsonPropertyName("cost_in_credits")]
        public string? CostInCredits { get; set; }

        [JsonPropertyName("length")]
        public string? Length { get; set; }

        [JsonPropertyName("max_atmosphering_speed")]
        public string? MaxAtmospheringSpeed { get; set; }

        [JsonPropertyName("crew")]
        public string? Crew { get; set; }

        [JsonPropertyName("passengers")]
        public string? Passengers { get; set; }

        [JsonPropertyName("cargo_capacity")]
        public string? CargoCapacity { get; set; }

        [JsonPropertyName("consumables")]
        public string? Consumables { get; set; }

        [JsonPropertyName("hyperdrive_rating")]
        public string? HyperdriveRating { get; set; }

        [JsonPropertyName("MGLT")]
        public string? MGLT { get; set; }

        [JsonPropertyName("starship_class")]
        public string? StarshipClass { get; set; }
    }
}
