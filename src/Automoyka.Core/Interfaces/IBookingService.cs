using Automoyka.Core.Models;

namespace Automoyka.Core.Interfaces;

/// <summary>Запись клиентов на услуги и контроль занятости постов.</summary>
public interface IBookingService
{
    Task<IReadOnlyList<DateTime>> GetAvailableSlotsAsync(
        int postId,
        DateTime date,
        int durationMinutes,
        CancellationToken cancellationToken = default);

    Task<Booking> CreateAsync(Booking booking, CancellationToken cancellationToken = default);
    Task MoveAsync(int bookingId, DateTime newStartTime, CancellationToken cancellationToken = default);
    Task CancelAsync(int bookingId, int cancelReasonId, int cancelledById, CancellationToken cancellationToken = default);
}
