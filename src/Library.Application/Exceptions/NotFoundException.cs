namespace Library.Application.Exceptions;

public sealed class NotFoundException(string message) : Exception(message)
{
    public static NotFoundException For(string entityName, object key) => new($"{entityName} '{key}' not found.");
}
