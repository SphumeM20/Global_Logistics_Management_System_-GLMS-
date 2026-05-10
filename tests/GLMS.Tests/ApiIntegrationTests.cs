using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GLMS.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GLMS.Tests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GlmsDbContext>));
                if (descriptor != null) services.Remove(descriptor);
                services.AddDbContext<GlmsDbContext>(options => options.UseInMemoryDatabase("GlmsIntegrationTests"));
            });
        });
    }

    [Fact]
    public async Task GetContracts_ReturnsOkAndJsonPayload()
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "Admin@123" });
        loginResponse.EnsureSuccessStatusCode();
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);

        var response = await client.GetAsync("/api/contracts");
        var json = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(json));
    }

    private record LoginResponse(string Token, DateTime ExpiresAtUtc);
}
