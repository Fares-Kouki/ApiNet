namespace Library.WebApi.Contracts.Auth;

public sealed record RegisterRequest(string Email, string Password, string Role = "Member");
