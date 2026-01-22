namespace Library.WebApi.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "Library";
    public string Audience { get; init; } = "Library";
    public string SigningKey { get; init; } = default!;
    public int ExpireMinutes { get; init; } = 120;
}
