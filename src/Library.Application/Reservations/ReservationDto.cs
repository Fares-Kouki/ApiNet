using Library.Domain.Reservations;

namespace Library.Application.Reservations;

public sealed record ReservationDto(Guid Id, Guid BookId, string MemberUserId, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt, ReservationStatus Status);
