using AgentHub.Agents;

namespace AgentHub.Tests;

public class ReportAgentTests
{

    public class FakeAgent : IAgent
    {
        public Task<string> GenerateAsync(string prompt, CancellationToken token)
        {
            return Task.FromResult("Przykładowa analiza AI");
        }
    }


    // {Method}_{Scenario}_{ExpectedBehavior}

    [Fact]
    public async Task GenerateAsync_WhenCalled_ShouldReturnReportWithAnalysis()
    {
        // Arrange
        var sut = new ReportAgent();  // sut = System Under Control
        var prompt = "Wdrożenie AI";
        var agent = new FakeAgent();


        // Act
        var result = await sut.GenerateAsync(prompt, agent);

        // Assert
        Assert.Contains(prompt, result);
        Assert.Contains("Przykładowa analiza AI", result);
        Assert.Contains("Rekomendacja:", result);
    }
}
