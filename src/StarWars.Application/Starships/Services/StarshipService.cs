using StarWars.Application.Starships.DTOs;
using StarWars.Application.Starships.Interfaces;

namespace StarWars.Application.Starships.Services;

/// <summary>
/// Service for starship-related operations
/// </summary>
public class StarshipService : IStarshipService
{
    private readonly IStarWarsApiClient _apiClient;
    private List<StarshipDto>? _cachedStarships;

    public StarshipService(IStarWarsApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IEnumerable<StarshipDto>> GetAllStarshipsAsync()
    {
        if (_cachedStarships == null)
        {
            var starships = await _apiClient.GetAllStarshipsAsync();
            _cachedStarships = starships.ToList();
        }

        return _cachedStarships;
    }

    public async Task<IEnumerable<string>> GetManufacturersAsync()
    {
        var starships = await GetAllStarshipsAsync();

        // Extract unique manufacturers, handling comma-separated values
        var manufacturers = starships
            .SelectMany(s => s.Manufacturer.Split(',', StringSplitOptions.RemoveEmptyEntries))
            .Select(m => m.Trim())
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            .OrderBy(m => m)
            .ToList();

        return manufacturers;
    }

    public async Task<IEnumerable<StarshipDto>> GetStarshipsByManufacturerAsync(string? manufacturer)
    {
        if (string.IsNullOrWhiteSpace(manufacturer))
        {
            return await GetAllStarshipsAsync();
        }

        var starships = await GetAllStarshipsAsync();
        var trimmedManufacturer = manufacturer.Trim();

        // Filter starships by manufacturer (handles comma-separated manufacturer fields)
        var filtered = starships
            .Where(s => !string.IsNullOrWhiteSpace(s.Manufacturer) &&
                s.Manufacturer
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(m => m.Trim())
                    .Contains(trimmedManufacturer, StringComparer.OrdinalIgnoreCase))
            .ToList();

        return filtered;
    }
}
