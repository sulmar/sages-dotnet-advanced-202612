using System.Diagnostics;

namespace AgentHub;

public static class ConsoleExtensions
{
    private const string Reset = "\u001b[0m";

    private static readonly Stopwatch Clock = Stopwatch.StartNew();

    public static void WriteLine(this string message, MessageType type = MessageType.Info)
    {
        Console.WriteLine($"{GetColor(type)}{FormatMessage(message)}{Reset}");
    }

    public static void Legend()
    {
        foreach (var messageType in Enum.GetValues<MessageType>())
        {
            $"Message type: {messageType}".WriteLine(messageType);
        }
    }

    private static string FormatMessage(string message) =>
        FormattableString.Invariant($"[{Clock.Elapsed.TotalSeconds:00.000}s] [#{Environment.CurrentManagedThreadId:D2}] {message}");

    private static string GetColor(MessageType type) => type switch
    {
        MessageType.Info       => "\u001b[38;2;230;237;243m",
        MessageType.Started    => "\u001b[38;2;37;99;235m",
        MessageType.Progress   => "\u001b[38;2;22;163;74m",
        MessageType.Success    => "\u001b[38;2;74;222;128m",
        MessageType.Error      => "\u001b[38;2;220;38;38m",
        MessageType.Cancelled  => "\u001b[38;2;245;158;11m",
        MessageType.Diagnostic => "\u001b[38;2;156;163;175m",
        _                      => Reset
    };
}
