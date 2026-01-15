using StarWars.Application.Starships.DTOs;

namespace StarWars.Application.Starships.Interfaces;

/// <summary>
/// Interface for the Star Wars API client
/// </summary>
public interface IStarWarsApiClient
{
    /// <summary>
    /// Fetches all starships from the SWAPI, handling pagination
    /// </summary>
    /// <returns>A list of all starships</returns>
    Task<IEnumerable<StarshipDto>> GetAllStarshipsAsync();

    /// <summary>
    /// Fetches a single starship by its UID
    /// </summary>
    /// <param name="uid">The unique identifier of the starship</param>
    /// <returns>The starship details or null if not found</returns>
    Task<StarshipDto?> GetStarshipByIdAsync(string uid);
}
