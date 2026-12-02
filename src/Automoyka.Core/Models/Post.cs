using Automoyka.Core.Enums;

namespace Automoyka.Core.Models;

public class Post
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public PostStatus Status { get; set; } = PostStatus.Active;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
