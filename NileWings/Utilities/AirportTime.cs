namespace NileWings.Utilities
{
    /// <summary>All NileWings airports are in Egypt; this keeps local-date math in one place.</summary>
    public static class AirportTime
    {
        public static readonly TimeSpan Offset = TimeSpan.FromHours(2);

        public static (DateTime StartUtc, DateTime EndUtc) DayRangeUtc(DateOnly day)
        {
            var start = day.ToDateTime(TimeOnly.MinValue) - Offset;
            return (DateTime.SpecifyKind(start, DateTimeKind.Utc), DateTime.SpecifyKind(start.AddDays(1), DateTimeKind.Utc));
        }

        public static DateTime ToLocal(DateTime utc) => DateTime.SpecifyKind(utc + Offset, DateTimeKind.Unspecified);
        public static DateOnly LocalDate(DateTime utc) => DateOnly.FromDateTime(ToLocal(utc));
        public static string Short(DateTime utc) => ToLocal(utc).ToString("dd MMM yyyy");
        public static string Clock(DateTime utc) => ToLocal(utc).ToString("HH:mm");
        public static string LongDate(DateTime utc) => ToLocal(utc).ToString("ddd, dd MMM yyyy");
    }
}
