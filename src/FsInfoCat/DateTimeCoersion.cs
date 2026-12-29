using System;

namespace FsInfoCat;

// TODO: Document DateTimeCoersion class
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
public class DateTimeCoersion : ValueCoersion<DateTime>
{
    /// <summary>
    /// Gets the default <see cref="DateTimeCoersion"/> instance.
    /// </summary>
    public static readonly new DateTimeCoersion Default = new();
    public static readonly DateTimeCoersion NormalizedToLocal = new Local();
    public static readonly DateTimeCoersion NormalizedToUtc = new Utc();
    public static readonly DateTimeCoersion NormalizedToSeconds = new Seconds();
    public static readonly DateTimeCoersion NormalizedToSecondsLocal = new SecondsLocal();
    public static readonly DateTimeCoersion NormalizedToSecondsUtc = new SecondsUtc();
    public static readonly DateTimeCoersion NormalizedToMinutes = new Minutes();
    public static readonly DateTimeCoersion NormalizedToMinutesLocal = new MinutesLocal();
    public static readonly DateTimeCoersion NormalizedToMinutesUtc = new MinutesUtc();
    public static readonly DateTimeCoersion NormalizedToHours = new Hours();
    public static readonly DateTimeCoersion NormalizedToHoursLocal = new HoursLocal();
    public static readonly DateTimeCoersion NormalizedToHoursUtc = new HoursUtc();
    public static readonly DateTimeCoersion NormalizedToDays = new Days();
    public static readonly DateTimeCoersion NormalizedToDaysLocal = new DaysLocal();
    public static readonly DateTimeCoersion NormalizedToDaysUtc = new DaysUtc();

    protected override DateTime OnConvert(object obj) => (obj is long ticks) ? new DateTime(ticks) :
        (obj is System.Data.SqlTypes.SqlDateTime sqlDateTime) ? sqlDateTime.Value :
        (obj is string s && DateTime.TryParse(s, out DateTime dateTime)) ? dateTime : base.OnConvert(obj);

    private static DateTime ToLocal(DateTime obj) => obj.Kind switch
    {
        DateTimeKind.Local => obj,
        DateTimeKind.Utc => obj.ToLocalTime(),
        _ => DateTime.SpecifyKind(obj, DateTimeKind.Local),
    };

    private static DateTime ToUtc(DateTime obj) => obj.Kind switch
    {
        DateTimeKind.Utc => obj,
        DateTimeKind.Local => obj.ToUniversalTime(),
        _ => DateTime.SpecifyKind(obj, DateTimeKind.Utc),
    };

    class Local : DateTimeCoersion
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToLocal(obj));
    }

    class Utc : DateTimeCoersion
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToUtc(obj));
    }

    class Seconds : DateTimeCoersion
    {
        public override DateTime Normalize(DateTime obj) => (obj.Ticks % TimeSpan.TicksPerSecond == 0) ? obj :
            new DateTime(obj.Year, obj.Month, obj.Day, obj.Hour, obj.Minute, obj.Second, 0, obj.Kind);
    }

    class SecondsLocal : Seconds
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToLocal(obj));
    }

    class SecondsUtc : Seconds
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToUtc(obj));
    }

    class Minutes : DateTimeCoersion
    {
        public override DateTime Normalize(DateTime obj) => (obj.Ticks % TimeSpan.TicksPerMinute == 0) ? obj :
            new DateTime(obj.Year, obj.Month, obj.Day, obj.Hour, obj.Minute, 0, 0, obj.Kind);
    }

    class MinutesLocal : Minutes
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToLocal(obj));
    }

    class MinutesUtc : Minutes
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToUtc(obj));
    }

    class Hours : DateTimeCoersion
    {
        public override DateTime Normalize(DateTime obj) => (obj.Ticks % TimeSpan.TicksPerHour == 0) ? obj :
            new DateTime(obj.Year, obj.Month, obj.Day, obj.Hour, 0, 0, 0, obj.Kind);
    }

    class HoursLocal : Hours
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToLocal(obj));
    }

    class HoursUtc : Hours
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToUtc(obj));
    }

    class Days : DateTimeCoersion
    {
        public override DateTime Normalize(DateTime obj) => (obj.Ticks % TimeSpan.TicksPerDay == 0) ? obj : obj.Date;
    }

    class DaysLocal : Days
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToLocal(obj));
    }

    class DaysUtc : Days
    {
        public override DateTime Normalize(DateTime obj) => base.Normalize(ToUtc(obj));
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

