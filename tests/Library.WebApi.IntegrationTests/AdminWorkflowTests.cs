using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Library.WebApi.Contracts.Auth;

namespace Library.WebApi.IntegrationTests;

public sealed class AdminWorkflowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AdminWorkflowTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new() { AllowAutoRedirect = false });
    }

    [Fact]
    public async Task Admin_Can_Create_Author_And_Book()
    {
        var loginResp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin@local", "Password1!"));
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var login = await loginResp.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.AccessToken);

        var authorResp = await _client.PostAsJsonAsync("/api/authors", new { fullName = "Octavia E. Butler" });
        authorResp.StatusCode.Should().Be(HttpStatusCode.Created);

        using var doc = System.Text.Json.JsonDocument.Parse(await authorResp.Content.ReadAsStringAsync());
        var authorId = doc.RootElement.GetProperty("id").GetGuid();

        var bookResp = await _client.PostAsJsonAsync("/api/books", new { isbn = "9780446364195", title = "Kindred", publicationYear = 1979, authorId });
        bookResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
