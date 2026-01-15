using StarWars.Application.Starships.DTOs;

namespace StarWars.Application.Starships.Interfaces;

/// <summary>
/// Interface for starship-related operations
/// </summary>
public interface IStarshipService
{
    /// <summary>
    /// Fetches all starships from the API
    /// </summary>
    /// <returns>A list of all starships</returns>
    Task<IEnumerable<StarshipDto>> GetAllStarshipsAsync();
}
