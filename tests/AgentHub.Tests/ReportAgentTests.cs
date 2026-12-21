using AgentHub.Agents;
using Microsoft.Extensions.Time.Testing;
using System.Reflection;
using static AgentHub.Tests.ReportAgentTests;

namespace AgentHub.Tests;

public class ReportAgentTests
{

    public class FakeAgent : IAgent
    {
        public Task<string> GenerateAsync(string prompt, CancellationToken token) => Task.FromResult("Przykładowa analiza AI");
    }

    public class FailingFakeAgent : IAgent
    {
        public Task<string> GenerateAsync(string prompt, CancellationToken token)
        {
            return Task.FromException<string>(new HttpRequestException("AI service unavailable"));
        }
    }


    // {Method}_{Scenario}_{ExpectedBehavior}

    [Fact]
    public async Task GenerateAsync_WhenCalled_ShouldReturnReportWithAnalysis()
    {
        // Arrange

        // dotnet add package Microsoft.Extensions.TimeProvider.Testing
        var timeProvider = new FakeTimeProvider();

        var sut = new ReportAgent(timeProvider);  // sut = System Under Control
        var prompt = "Wdrożenie AI";
        var agent = new FakeAgent();

        // Act
        var task = sut.GenerateAsync(prompt, agent);

        for (int percent = 0; percent <= 100; percent += 20)
        {
            // Metoda Advance() przesuwa wirtualny czas o wskazany interwał, bez rzeczywistego czekania
            timeProvider.Advance(TimeSpan.FromSeconds(3));

            // Na co wpływa Advance() ?
            // Task.Delay(duration, timeProvider)
            // new PeriodicTimer(period, timeProvider)
            // new CancellationTokenSource(timeout, timeProvider)

        }

        var result = await task.WaitAsync(TimeSpan.FromSeconds(3), timeProvider);

        // Assert
        Assert.Contains(prompt, result);
        Assert.Contains("Przykładowa analiza AI", result);
        Assert.Contains("Rekomendacja:", result);
    }

    [Fact]
    public async Task GenerateAsync_WhenAgentFails_ShouldThrowException()
    {
        // Arrange
        var sut = new ReportAgent();  // sut = System Under Control
        var prompt = "Wdrożenie AI";
        var agent = new FailingFakeAgent();

        // Act
        var task = sut.GenerateAsync(prompt, agent);

        // Assert
        await Assert.ThrowsAnyAsync<HttpRequestException>(() => task);
    }


    [Fact]
    public async Task GenerateAsync_WhenCancelled_ShouldThrowOperationCancelledException()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        var sut = new ReportAgent(timeProvider);  // sut = System Under Control
        var prompt = "Wdrożenie AI";
        var agent = new FakeAgent();

        using var cts = new CancellationTokenSource();

        // Act
        var task = sut.GenerateAsync(prompt, agent, cts.Token);
                
        for (int percent = 0; percent <= 100; percent += 20)
        {
            // Metoda Advance() przesuwa wirtualny czas o wskazany interwał, bez rzeczywistego czekania
            timeProvider.Advance(TimeSpan.FromSeconds(3));

            if (percent > 50)
                cts.Cancel();

            // Na co wpływa Advance() ?
            // Task.Delay(duration, timeProvider)
            // new PeriodicTimer(period, timeProvider)
            // new CancellationTokenSource(timeout, timeProvider)
        }

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);

        Assert.True(task.IsCanceled);
    }


    public class FakeProgress<T> : IProgress<T>
    {
        public List<T> Values { get; } = [];
        public void Report(T value)
        {
            Values.Add(value);
        }
    }

    [Fact]
    public async Task GenerateAsync_WhenCalled_ShouldReportProgress()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();        
        var sut = new ReportAgent(timeProvider);
        var prompt = "Wdrożenie AI";
        var agent = new FakeAgent();
        var progress = new FakeProgress<int>();

        // Act
        var task = sut.GenerateAsync(prompt, agent, progress: progress);

        for (int percent = 0; percent <= 100; percent += 20)
        {
            // Metoda Advance() przesuwa wirtualny czas o wskazany interwał, bez rzeczywistego czekania
            timeProvider.Advance(TimeSpan.FromSeconds(3));           
        }

        // Assert
        Assert.Equal([0, 20, 40, 60, 80, 100], progress.Values);

    }
}
