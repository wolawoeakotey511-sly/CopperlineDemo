namespace CopperlineDemo.Models;

public class Departure
{
    public string Id { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
}