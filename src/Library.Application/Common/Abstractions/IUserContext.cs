namespace Library.Application.Common.Abstractions;

public interface IUserContext
{
    string? UserId { get; }
    bool IsInRole(string role);
}
