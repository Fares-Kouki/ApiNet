using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Library.WebApi.Contracts.Auth;

namespace Library.WebApi.IntegrationTests;

public sealed class AuthAndBooksTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthAndBooksTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new() { AllowAutoRedirect = false });
    }

    [Fact]
    public async Task Get_Books_Should_Be_Public()
    {
        var resp = await _client.GetAsync("/api/books");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_Book_Should_Require_Auth()
    {
        var resp = await _client.PostAsJsonAsync("/api/books", new { isbn = "x", title = "y", publicationYear = 2020, authorId = Guid.NewGuid() });
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_Should_Return_Jwt()
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin@local", "Password1!"));
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var login = await resp.Content.ReadFromJsonAsync<LoginResponse>();
        login!.AccessToken.Should().NotBeNullOrWhiteSpace();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
    }
}
