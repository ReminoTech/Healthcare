using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Healthcare.Application.DTOs;
using Xunit;

public class AppointmentAuthIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AppointmentAuthIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record TokenResponse(string access_token);
    private record LoginDto(string Username, string? Password, string[]? Roles);

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();
        var dto = new AppointmentDto(0, 1, DateTime.Today.AddHours(11), 30, "Anon");
        var res = await client.PostAsJsonAsync("/api/appointments", dto);
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Post_WithViewerRole_Returns403()
    {
        var client = _factory.CreateClient();

        // Get token with insufficient role
        var tokenRes = await client.PostAsJsonAsync("/auth/token", new LoginDto("viewer1", null, new[] { "Viewer" }));
        tokenRes.EnsureSuccessStatusCode();
        var token = (await tokenRes.Content.ReadFromJsonAsync<TokenResponse>())!.access_token;
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new AppointmentDto(0, 1, DateTime.Today.AddHours(11), 30, "Viewer Try");
        var res = await client.PostAsJsonAsync("/api/appointments", dto);

        res.StatusCode.Should().Be(HttpStatusCode.Forbidden); // [Authorize(Roles="Admin,Clerk")] expected
    }

    [Fact]
    public async Task Post_WithClerkRole_NonOverlapping_Returns201()
    {
        var client = _factory.CreateClient();

        // Token with write role
        var tokenRes = await client.PostAsJsonAsync("/auth/token", new LoginDto("clerk1", null, new[] { "Clerk" }));
        tokenRes.EnsureSuccessStatusCode();
        var token = (await tokenRes.Content.ReadFromJsonAsync<TokenResponse>())!.access_token;
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Non-overlapping: 11:30 (existing is 10:00–10:30)
        var dto = new AppointmentDto(0, 1, DateTime.Today.AddHours(11).AddMinutes(30), 30, "Valid Client");
        var res = await client.PostAsJsonAsync("/api/appointments", dto);

        res.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Post_WithClerkRole_Overlapping_Returns400()
    {
        var client = _factory.CreateClient();

        var tokenRes = await client.PostAsJsonAsync("/auth/token", new LoginDto("clerk1", null, new[] { "Clerk" }));
        tokenRes.EnsureSuccessStatusCode();
        var token = (await tokenRes.Content.ReadFromJsonAsync<TokenResponse>())!.access_token;
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Overlaps with seeded 10:00–10:30 (10:15–10:45)
        var dto = new AppointmentDto(0, 1, DateTime.Today.AddHours(10).AddMinutes(15), 30, "Overlap Client");
        var res = await client.PostAsJsonAsync("/api/appointments", dto);

        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await res.Content.ReadAsStringAsync();
        body.Should().Contain("overlaps", "Should expose overlap reason in validation details");
    }
}
