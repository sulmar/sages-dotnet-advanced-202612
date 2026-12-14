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


public static class DateTimeExtensions
{
    // public static bool IsHoliday(this DateTime date) => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;

    extension(DateTime date)
    {
        public bool IsHoliday() => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }
}