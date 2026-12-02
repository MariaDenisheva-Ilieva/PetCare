namespace PetCare.Services;

public static class AppointmentTimeRules
{
    private static readonly TimeZoneInfo ClinicTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");

    public static (DateTimeOffset? StartsAt, string? Error) Validate(
        DateTime selectedStart,
        DateTimeOffset now)
    {
        var localStart = DateTime.SpecifyKind(selectedStart, DateTimeKind.Unspecified);

        if (localStart.TimeOfDay.Ticks % TimeSpan.FromMinutes(30).Ticks != 0)
        {
            return (null, "Изберете час, който започва на :00 или :30.");
        }

        if (ClinicTimeZone.IsInvalidTime(localStart) ||
            ClinicTimeZone.IsAmbiguousTime(localStart))
        {
            return (null, "Изберете друг час заради смяната на часовото време.");
        }

        var startsAt = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(localStart, ClinicTimeZone));

        if (startsAt <= now)
        {
            return (null, "Изберете дата и час в бъдещето.");
        }

        return (startsAt, null);
    }
}