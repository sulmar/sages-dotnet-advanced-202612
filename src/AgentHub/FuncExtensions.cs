namespace AgentHub;

public static class FuncExtensions
{
    //public static Func<TInput, TOutput> Then<TInput, TIntermediate, TOutput>(
    //    this Func<TInput, TIntermediate> first,
    //    Func<TIntermediate, TOutput> second) => input => second(first(input));


    extension<TInput, TIntermediate>(Func<TInput, TIntermediate> first)
    {
        public Func<TInput, TOutput> Then<TOutput>(Func<TIntermediate, TOutput> second) => input => second(first(input));
    }
}
