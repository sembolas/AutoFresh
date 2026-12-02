namespace Automoyka.Core.Models;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Booking> CreatedBookings { get; set; } = new List<Booking>();
    public ICollection<Booking> CancelledBookings { get; set; } = new List<Booking>();
}
