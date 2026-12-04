namespace Forumz.Infrastructure;

/// <summary>Formats a UTC timestamp for a post. Relative text is approximate; the title attribute keeps the clock time.</summary>
internal static class ForumTime
{
    public static string Format(DateTime utc, bool relative, TimeProvider time, IStringLocalizer text)
    {
        if (!relative)
        {
            return utc.ToLocalTime().ToString("g");
        }

        var delta = time.GetUtcNow().UtcDateTime - DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        if (delta < TimeSpan.Zero)
        {
            delta = TimeSpan.Zero;
        }

        return delta.TotalMinutes < 1
            ? text[ForumzStrings.Time.JustNow]
            : delta.TotalMinutes < 60
                ? text[ForumzStrings.Time.MinutesAgo, (int)delta.TotalMinutes]
                : delta.TotalHours < 24
                    ? text[ForumzStrings.Time.HoursAgo, (int)delta.TotalHours]
                    : delta.TotalDays < 14
                        ? text[ForumzStrings.Time.DaysAgo, (int)delta.TotalDays]
                        : utc.ToLocalTime().ToString("g");
    }

    public static string Exact(DateTime utc) => utc.ToLocalTime().ToString("f");
}