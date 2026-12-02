namespace Automoyka.Core.Models;

public class Car
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int ModelId { get; set; }
    public Model? Model { get; set; }
    public string PlateNumber { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
