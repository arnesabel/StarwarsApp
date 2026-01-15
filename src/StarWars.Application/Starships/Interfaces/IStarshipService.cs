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

    /// <summary>
    /// Extracts unique manufacturers from all starships
    /// </summary>
    /// <returns>A list of unique manufacturer names</returns>
    Task<IEnumerable<string>> GetManufacturersAsync();

    /// <summary>
    /// Filters starships by manufacturer
    /// </summary>
    /// <param name="manufacturer">The manufacturer name to filter by. If null or empty, returns all starships.</param>
    /// <returns>A filtered list of starships</returns>
    Task<IEnumerable<StarshipDto>> GetStarshipsByManufacturerAsync(string? manufacturer);
}
