using Library.Application.Common.Abstractions;

namespace Library.Application.UnitTests.Helpers;

public sealed class FixedDateTimeProvider(DateTimeOffset now) : IDateTimeProvider
{
    public DateTimeOffset UtcNow { get; } = now;
}
