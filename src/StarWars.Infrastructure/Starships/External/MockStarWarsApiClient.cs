using StarWars.Application.Starships.DTOs;
using StarWars.Application.Starships.Interfaces;

namespace StarWars.Infrastructure.Starships.External;

/// <summary>
/// Mock implementation of IStarWarsApiClient for testing purposes
/// Returns predefined starship data without making HTTP requests
/// </summary>
public class MockStarWarsApiClient : IStarWarsApiClient
{
    private readonly List<StarshipDto> _mockStarships;

    public MockStarWarsApiClient()
    {
        _mockStarships = new List<StarshipDto>
        {
            new StarshipDto
            {
                Uid = "1",
                Name = "CR90 corvette",
                Model = "CR90 corvette",
                Manufacturer = "Corellian Engineering Corporation",
                CostInCredits = "3500000",
                Length = "150",
                MaxAtmospheringSpeed = "950",
                Crew = "30-165",
                Passengers = "600",
                CargoCapacity = "3000000",
                Consumables = "1 year",
                HyperdriveRating = "2.0",
                MGLT = "60",
                StarshipClass = "corvette"
            },
            new StarshipDto
            {
                Uid = "2",
                Name = "Star Destroyer",
                Model = "Imperial I-class Star Destroyer",
                Manufacturer = "Kuat Drive Yards",
                CostInCredits = "150000000",
                Length = "1,600",
                MaxAtmospheringSpeed = "975",
                Crew = "47,060",
                Passengers = "n/a",
                CargoCapacity = "36000000",
                Consumables = "2 years",
                HyperdriveRating = "2.0",
                MGLT = "60",
                StarshipClass = "Star Destroyer"
            },
            new StarshipDto
            {
                Uid = "3",
                Name = "Sentinel-class landing craft",
                Model = "Sentinel-class landing craft",
                Manufacturer = "Sienar Fleet Systems",
                CostInCredits = "240000",
                Length = "38",
                MaxAtmospheringSpeed = "1000",
                Crew = "5",
                Passengers = "75",
                CargoCapacity = "180000",
                Consumables = "1 month",
                HyperdriveRating = "1.0",
                MGLT = "70",
                StarshipClass = "landing craft"
            },
            new StarshipDto
            {
                Uid = "4",
                Name = "Death Star",
                Model = "DS-1 Orbital Battle Station",
                Manufacturer = "Imperial Department of Military Research, Sienar Fleet Systems",
                CostInCredits = "1000000000000",
                Length = "120000",
                MaxAtmospheringSpeed = "n/a",
                Crew = "342,953",
                Passengers = "843,342",
                CargoCapacity = "1000000000000",
                Consumables = "3 years",
                HyperdriveRating = "4.0",
                MGLT = "10",
                StarshipClass = "Deep Space Mobile Battlestation"
            },
            new StarshipDto
            {
                Uid = "5",
                Name = "Millennium Falcon",
                Model = "YT-1300 light freighter",
                Manufacturer = "Corellian Engineering Corporation",
                CostInCredits = "100000",
                Length = "34.37",
                MaxAtmospheringSpeed = "1050",
                Crew = "4",
                Passengers = "6",
                CargoCapacity = "100000",
                Consumables = "2 months",
                HyperdriveRating = "0.5",
                MGLT = "75",
                StarshipClass = "Light freighter"
            },
            new StarshipDto
            {
                Uid = "6",
                Name = "Y-wing",
                Model = "BTL Y-wing",
                Manufacturer = "Koensayr Manufacturing",
                CostInCredits = "134999",
                Length = "14",
                MaxAtmospheringSpeed = "1000km",
                Crew = "2",
                Passengers = "0",
                CargoCapacity = "110",
                Consumables = "1 week",
                HyperdriveRating = "1.0",
                MGLT = "80",
                StarshipClass = "assault starfighter"
            },
            new StarshipDto
            {
                Uid = "7",
                Name = "X-wing",
                Model = "T-65 X-wing",
                Manufacturer = "Incom Corporation",
                CostInCredits = "149999",
                Length = "12.5",
                MaxAtmospheringSpeed = "1050",
                Crew = "1",
                Passengers = "0",
                CargoCapacity = "110",
                Consumables = "1 week",
                HyperdriveRating = "1.0",
                MGLT = "100",
                StarshipClass = "Starfighter"
            },
            new StarshipDto
            {
                Uid = "8",
                Name = "TIE Advanced x1",
                Model = "TIE Advanced x1",
                Manufacturer = "Sienar Fleet Systems",
                CostInCredits = "unknown",
                Length = "9.2",
                MaxAtmospheringSpeed = "1200",
                Crew = "1",
                Passengers = "0",
                CargoCapacity = "150",
                Consumables = "5 days",
                HyperdriveRating = "1.0",
                MGLT = "105",
                StarshipClass = "Starfighter"
            },
            new StarshipDto
            {
                Uid = "9",
                Name = "Executor",
                Model = "Executor-class star dreadnought",
                Manufacturer = "Kuat Drive Yards, Fondor Shipyards",
                CostInCredits = "1143350000",
                Length = "19000",
                MaxAtmospheringSpeed = "n/a",
                Crew = "279,144",
                Passengers = "38000",
                CargoCapacity = "250000000",
                Consumables = "6 years",
                HyperdriveRating = "2.0",
                MGLT = "40",
                StarshipClass = "Star dreadnought"
            },
            new StarshipDto
            {
                Uid = "10",
                Name = "Rebel transport",
                Model = "GR-75 medium transport",
                Manufacturer = "Gallofree Yards, Inc.",
                CostInCredits = "unknown",
                Length = "90",
                MaxAtmospheringSpeed = "650",
                Crew = "6",
                Passengers = "90",
                CargoCapacity = "19000000",
                Consumables = "6 months",
                HyperdriveRating = "4.0",
                MGLT = "20",
                StarshipClass = "Medium transport"
            }
        };
    }

    public Task<IEnumerable<StarshipDto>> GetAllStarshipsAsync()
    {
        // Simulate a small delay like a real API call
        return Task.FromResult<IEnumerable<StarshipDto>>(_mockStarships);
    }

    public Task<StarshipDto?> GetStarshipByIdAsync(string uid)
    {
        var starship = _mockStarships.FirstOrDefault(s => s.Uid == uid);
        return Task.FromResult<StarshipDto?>(starship);
    }
}
