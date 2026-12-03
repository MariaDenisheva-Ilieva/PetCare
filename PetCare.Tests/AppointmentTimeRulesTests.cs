using PetCare.Services;
using Xunit;

namespace PetCare.Tests;

public class AppointmentTimeRulesTests
{
    private static readonly DateTimeOffset TestNow =
        new(2026, 12, 2, 8, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    public void Validate_AcceptsFutureSlotAndConvertsSofiaTimeToUtc(int minute)
    {
        var localStart = new DateTime(2026, 12, 3, 10, minute, 0);
        var expected = new DateTimeOffset(2026, 12, 3, 8, minute, 0, TimeSpan.Zero);

        var result = AppointmentTimeRules.Validate(localStart, TestNow);

        Assert.Null(result.Error);
        var startsAt = Assert.IsType<DateTimeOffset>(result.StartsAt);
        Assert.Equal(expected, startsAt);
        Assert.Equal(TimeSpan.Zero, startsAt.Offset);
    }

    [Fact]
    public void Validate_RejectsStartOutsideHalfHourSlots()
    {
        var localStart = new DateTime(2026, 12, 3, 10, 15, 0);

        var result = AppointmentTimeRules.Validate(localStart, TestNow);

        Assert.Null(result.StartsAt);
        Assert.Equal("Изберете час, който започва на :00 или :30.", result.Error);
    }

    [Theory]
    [InlineData(9, 30)]
    [InlineData(10, 0)]
    public void Validate_RejectsPastAndCurrentSlots(int hour, int minute)
    {
        var localStart = new DateTime(2026, 12, 2, hour, minute, 0);

        var result = AppointmentTimeRules.Validate(localStart, TestNow);

        Assert.Null(result.StartsAt);
        Assert.Equal("Изберете дата и час в бъдещето.", result.Error);
    }

    [Theory]
    [InlineData(3, 28)]
    [InlineData(10, 31)]
    public void Validate_RejectsSkippedAndRepeatedLocalTimes(int month, int day)
    {
        var localStart = new DateTime(2027, month, day, 3, 30, 0);

        var result = AppointmentTimeRules.Validate(localStart, TestNow);

        Assert.Null(result.StartsAt);
        Assert.Equal("Изберете друг час заради смяната на часовото време.", result.Error);
    }
}