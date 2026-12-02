using Automoyka.Core.Enums;

namespace Automoyka.Core.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public ServiceStatus Status { get; set; } = ServiceStatus.Active;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
