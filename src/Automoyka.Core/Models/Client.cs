namespace Automoyka.Core.Models;

public class Client
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<Car> Cars { get; set; } = new List<Car>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public string FullName => string.Join(' ', new[] { LastName, FirstName, MiddleName }
        .Where(part => !string.IsNullOrWhiteSpace(part)));
}
