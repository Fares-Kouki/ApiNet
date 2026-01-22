using Library.Domain.Common;
using Library.Domain.Books;

namespace Library.Domain.Reservations;

public sealed class Reservation : AuditableEntity<Guid>
{
    private Reservation() : base(Guid.Empty) { }

    public Reservation(Guid id, BookId bookId, string memberUserId, DateTimeOffset createdAt, DateTimeOffset expiresAt) : base(id)
    {
        BookId = bookId;
        MemberUserId = memberUserId;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        Status = ReservationStatus.Active;
    }

    public BookId BookId { get; private set; }
    public string MemberUserId { get; private set; } = default!;

    public DateTimeOffset ExpiresAt { get; private set; }

    public ReservationStatus Status { get; private set; }

    public void Cancel()
    {
        if (Status != ReservationStatus.Active) return;
        Status = ReservationStatus.Cancelled;
        Touch();
    }

    public void Fulfill()
    {
        if (Status != ReservationStatus.Active) return;
        Status = ReservationStatus.Fulfilled;
        Touch();
    }

    public void ExpireIfNeeded(DateTimeOffset now)
    {
        if (Status != ReservationStatus.Active) return;
        if (now > ExpiresAt)
        {
            Status = ReservationStatus.Expired;
            Touch();
        }
    }
}
