namespace Library.WebApi.Contracts.Auth;

public sealed record LoginResponse(string AccessToken, string TokenType, int ExpiresInSeconds);
