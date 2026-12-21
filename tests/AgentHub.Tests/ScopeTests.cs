using AgentHub.Agents;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub.Tests;

public class ScopeTests
{
    [Fact]
    public void Scoped_RegisteredBySingleton_ShouldReturnSameInstanceWithApplication()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddSingleton<AgentSession>();

        using var provider = services.BuildServiceProvider();             
        using var scope = provider.CreateScope();

        // Act
        var session1 = scope.ServiceProvider.GetRequiredService<AgentSession>();
        var session2 = scope.ServiceProvider.GetRequiredService<AgentSession>();


        // Assert
        Assert.Same(session1, session2);
        Assert.Equal(session1.Id, session2.Id);

    }


    [Fact]
    public void Scoped_RegisteredByTransient_ShouldReturnNotSameInstanceWithApplication()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddTransient<AgentSession>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var session1 = scope.ServiceProvider.GetRequiredService<AgentSession>();
        var session2 = scope.ServiceProvider.GetRequiredService<AgentSession>();


        // Assert
        Assert.NotSame(session1, session2);
        Assert.NotEqual(session1.Id, session2.Id);
    }

    [Fact]
    public void Scoped_RegisteredByScoped_ShouldReturnSameInstanceWithScope()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddScoped<AgentSession>();

        using var provider = services.BuildServiceProvider();

        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();

        // Act
        var session1 = scope1.ServiceProvider.GetRequiredService<AgentSession>();
        var session2 = scope1.ServiceProvider.GetRequiredService<AgentSession>();

        var session3 = scope2.ServiceProvider.GetRequiredService<AgentSession>();

        // Assert
        Assert.Same(session1, session2);
        Assert.NotSame(session2, session3);
        

    }
}
