using AgentHub.Agents;
using Microsoft.Extensions.Time.Testing;

namespace AgentHub.Tests;

// Moq / FakeItEasy / NSubstitute

public class ReportSchedulerTests
{
    public class FakeAgent : IAgent
    {
        private readonly SemaphoreSlim signal = new(0);
        public int CallCount { get; private set; }
        public Task<string> GenerateAsync(string prompt, CancellationToken token)
        {
            CallCount++;

            signal.Release();

            return Task.FromResult("Przykładowa analiza AI");
        }

        public Task WaitForNextTickAsync()
        {
            return signal.WaitAsync(TimeSpan.FromSeconds(2));
        }
    }

    [Fact]
    public async Task RunAsync_WhenCalled_ShouldGenerateReportEveryInterval()
    {
        // Arrange
        var interval = TimeSpan.FromSeconds(10);
        var agent = new FakeAgent();
        var timeProvider = new FakeTimeProvider();
        var sut = new ReportScheduler(agent, interval, timeProvider);
        var cts = new CancellationTokenSource();

        // Act
        var task = sut.RunAsync("AI", cts.Token);

        // Assert      

        // Symulujemy uplyw czasu
        timeProvider.Advance(interval);

        await agent.WaitForNextTickAsync();

        Assert.Equal(1, agent.CallCount);

        // Symulujemy uplyw czasu
        timeProvider.Advance(interval);

        await agent.WaitForNextTickAsync();

        Assert.Equal(2, agent.CallCount);

        // Symulujemy uplyw czasu
        timeProvider.Advance(interval);

        Assert.Equal(3, agent.CallCount);        
    }
}
