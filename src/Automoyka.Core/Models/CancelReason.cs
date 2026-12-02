namespace Automoyka.Core.Models;

public class CancelReason
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
