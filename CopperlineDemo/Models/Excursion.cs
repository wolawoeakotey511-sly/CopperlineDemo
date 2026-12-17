namespace CopperlineDemo.Models;

public class Excursion
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public double BasePrice { get; set; }
    public string VesselName { get; set; } = string.Empty;
    public int VesselCapacity { get; set; }
    public string Route { get; set; } = string.Empty;
    public List<Departure> Departures { get; set; } = new();
}