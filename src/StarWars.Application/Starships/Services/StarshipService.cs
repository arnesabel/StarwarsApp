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
}
