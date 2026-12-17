using CopperlineDemo.Models;

namespace CopperlineDemo.Data;

public static class MockData
{
    public static List<Excursion> Excursions = new()
    {
        new Excursion
        {
            Id = "EX-001",
            Name = "Moscow River Sightseeing",
            Description = "A classic sightseeing cruise covering Moscow's iconic embankments, the Kremlin, and Gorky Park.",
            DurationMinutes = 90,
            BasePrice = 1200,
            VesselName = "Moskva-1",
            VesselCapacity = 120,
            Route = "Kremlin → Gorky Park → Kremlin",
            Departures = new()
            {
                new Departure { Id = "DEP-001", DateTime = DateTime.Now.AddHours(2), TotalSeats = 120, AvailableSeats = 45 },
                new Departure { Id = "DEP-002", DateTime = DateTime.Now.AddHours(5), TotalSeats = 120, AvailableSeats = 12 },
                new Departure { Id = "DEP-003", DateTime = DateTime.Now.AddDays(1).AddHours(3), TotalSeats = 120, AvailableSeats = 80 },
            }
        },
        new Excursion
        {
            Id = "EX-002",
            Name = "Evening Leisure Cruise",
            Description = "A relaxed two-hour evening voyage with panoramic views of the illuminated city.",
            DurationMinutes = 120,
            BasePrice = 1800,
            VesselName = "Moskva-2",
            VesselCapacity = 90,
            Route = "Kremlin → Luzhniki → Kremlin",
            Departures = new()
            {
                new Departure { Id = "DEP-004", DateTime = DateTime.Now.AddHours(8), TotalSeats = 90, AvailableSeats = 30 },
                new Departure { Id = "DEP-005", DateTime = DateTime.Now.AddDays(1).AddHours(8), TotalSeats = 90, AvailableSeats = 60 },
            }
        },
        new Excursion
        {
            Id = "EX-003",
            Name = "Corporate Event Package",
            Description = "A three-hour private package for corporate events, with catering and audio equipment.",
            DurationMinutes = 180,
            BasePrice = 15000,
            VesselName = "Moskva-3",
            VesselCapacity = 60,
            Route = "Custom route",
            Departures = new()
            {
                new Departure { Id = "DEP-006", DateTime = DateTime.Now.AddDays(7), TotalSeats = 60, AvailableSeats = 60 },
            }
        }
    };
}