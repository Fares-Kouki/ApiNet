using Library.Application.Common.Abstractions;

namespace Library.Application.UnitTests.Helpers;

public sealed class FakeUserContext(string? userId, params string[] roles) : IUserContext
{
    private readonly HashSet<string> _roles = roles.ToHashSet(StringComparer.OrdinalIgnoreCase);

    public string? UserId { get; } = userId;

    public bool IsInRole(string role) => _roles.Contains(role);
}
