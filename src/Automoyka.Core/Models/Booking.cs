using Automoyka.Core.Enums;

namespace Automoyka.Core.Models;

public class Booking
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    public int PostId { get; set; }
    public Post? Post { get; set; }

    public int CreatedById { get; set; }
    public User? CreatedBy { get; set; }

    public int? CancelledById { get; set; }
    public User? CancelledBy { get; set; }

    public int? CancelReasonId { get; set; }
    public CancelReason? CancelReason { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Planned;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}
