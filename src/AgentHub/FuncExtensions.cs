namespace AgentHub;

public static class FuncExtensions
{
    public static Func<TInput, TOutput> Then<TInput, TIntermediate, TOutput>(
        this Func<TInput, TIntermediate> first,
        Func<TIntermediate, TOutput> second) => input => second(first(input));
}
