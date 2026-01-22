namespace Library.Application.Exceptions;

public sealed class ConflictException(string message) : Exception(message)
{
}
