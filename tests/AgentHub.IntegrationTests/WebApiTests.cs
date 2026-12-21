using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;

namespace AgentHub.IntegrationTests;

public class WebApiTests
{
    [Fact]
    public async Task GetHome_ShouldReturnOk()
    {
        // Arrange

        // dotnet add package Microsoft.AspNetCore.Mvc.Testing
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    }

    [Fact]
    public async Task GetSessions_ShouldReturnOk()
    {
        // Arrange

        // dotnet add package Microsoft.AspNetCore.Mvc.Testing
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        var result = await client.GetFromJsonAsync<SessionReponse>("/api/sessions");

        // Assert        
        Assert.Equal(result.Session1, result.Session2);

    }


    [Fact]
    public async Task GetSessions_WhenSingleton_ShouldReturnOk()
    {
        // Arrange

        // dotnet add package Microsoft.AspNetCore.Mvc.Testing
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<AgentSession>();
                    services.AddSingleton<AgentSession>();
                });
            })
            ;
        using var client = factory.CreateClient();

        // Act
        var result = await client.GetFromJsonAsync<SessionReponse>("/api/sessions");

        // Assert        
        Assert.Equal(result.Session1, result.Session2);

    }

}
