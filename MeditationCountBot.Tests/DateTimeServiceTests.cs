using MeditationCountBot.Services;

namespace MeditationCountBot.Tests;

public class DateTimeServiceTests
{
    [Fact]
    public void DateTimeUtcNowTest()
    {
        var dateTimeService = new DateTimeService();
        var utcNow = dateTimeService.GetDateTimeUtcNow();
        Assert.Equal(DateTime.UtcNow.Date, utcNow.Date);
        Assert.Equal(DateTime.UtcNow.Hour, utcNow.Hour);
        Assert.Equal(DateTime.UtcNow.Minute, utcNow.Minute);
        Assert.Equal(DateTime.UtcNow.Second, utcNow.Second);
    }
    
    [Fact]
    public void DateTimeNowTest()
    {
        var dateTimeService = new DateTimeService();
        var now = dateTimeService.GetDateTimeNow(TimeSpan.FromHours(3));
        var expectNow = DateTime.UtcNow.AddHours(3);
        Assert.Equal(expectNow.Date, now.Date);
        Assert.Equal(expectNow.Hour, now.Hour);
        Assert.Equal(expectNow.Minute, now.Minute);
        Assert.Equal(expectNow.Second, now.Second);
    }
    
    [Fact]
    public void DateTimeWithOffsetTest()
    {
        var dateTimeService = new DateTimeService();
        var now = dateTimeService.GetDateTimeWithOffset(DateTime.Parse("2024-07-24T09:38:57Z"), TimeSpan.FromHours(3));
        Assert.Equal(2024, now.Year);
        Assert.Equal(7, now.Month);
        Assert.Equal(24, now.Day);
        Assert.Equal(12, now.Hour);
        Assert.Equal(38, now.Minute);
        Assert.Equal(57, now.Second);
    }
    
    [Fact]
    public void DateTimeWithOffsetNextDayTest()
    {
        var dateTimeService = new DateTimeService();
        var now = dateTimeService.GetDateTimeWithOffset(DateTime.Parse("2024-07-24T23:38:57Z"), TimeSpan.FromHours(3));
        Assert.Equal(2024, now.Year);
        Assert.Equal(7, now.Month);
        Assert.Equal(25, now.Day);
        Assert.Equal(2, now.Hour);
        Assert.Equal(38, now.Minute);
        Assert.Equal(57, now.Second);
    }
    
    [Fact]
    public void FirstDayOfWeekTest()
    {
        var dateTimeService = new DateTimeService();
        Assert.Equal(DateTime.Parse("2025-02-03 21:00:00"), dateTimeService.FirstDayOfWeek(DateTime.Parse("2025-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-03-31 21:00:00"), dateTimeService.FirstDayOfWeek(DateTime.Parse("2025-03-31 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-04-07 21:00:00"), dateTimeService.FirstDayOfWeek(DateTime.Parse("2025-04-12 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-12-29 21:00:00"), dateTimeService.FirstDayOfWeek(DateTime.Parse("2025-12-31 21:00:00")));
    }
    
    [Fact]
    public void LastDayOfWeekTest()
    {
        var dateTimeService = new DateTimeService();
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-03 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-04 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-06 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-07 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-08 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-02-09 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-02-09 21:00:00")));
        
        Assert.Equal(DateTime.Parse("2025-04-06 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-03-31 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-04-13 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-04-12 21:00:00")));
        Assert.Equal(DateTime.Parse("2026-01-04 21:00:00"), dateTimeService.LastDayOfWeek(DateTime.Parse("2025-12-31 21:00:00")));
    }
    
    [Fact]
    public void FirstDayOfMonthTest()
    {
        var dateTimeService = new DateTimeService();
        Assert.Equal(DateTime.Parse("2025-02-01 21:00:00"), dateTimeService.FirstDayOfMonth(DateTime.Parse("2025-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-03-01 21:00:00"), dateTimeService.FirstDayOfMonth(DateTime.Parse("2025-03-31 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-04-01 21:00:00"), dateTimeService.FirstDayOfMonth(DateTime.Parse("2025-04-12 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-12-01 21:00:00"), dateTimeService.FirstDayOfMonth(DateTime.Parse("2025-12-31 21:00:00")));
    }
    
    [Fact]
    public void LastDayOfMonthTest()
    {
        var dateTimeService = new DateTimeService();
        Assert.Equal(DateTime.Parse("2025-02-28 21:00:00"), dateTimeService.LastDayOfMonth(DateTime.Parse("2025-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2024-02-29 21:00:00"), dateTimeService.LastDayOfMonth(DateTime.Parse("2024-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-03-31 21:00:00"), dateTimeService.LastDayOfMonth(DateTime.Parse("2025-03-31 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-04-30 21:00:00"), dateTimeService.LastDayOfMonth(DateTime.Parse("2025-04-12 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-12-31 21:00:00"), dateTimeService.LastDayOfMonth(DateTime.Parse("2025-12-31 21:00:00")));
    }
    
    [Fact]
    public void FirsDayOfYearTest()
    {
        var dateTimeService = new DateTimeService();
        Assert.Equal(DateTime.Parse("2025-01-01 21:00:00"), dateTimeService.FirstDayOfYear(DateTime.Parse("2025-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2024-01-01 21:00:00"), dateTimeService.FirstDayOfYear(DateTime.Parse("2024-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-01-01 21:00:00"), dateTimeService.FirstDayOfYear(DateTime.Parse("2025-12-31 21:00:00")));
    }
    
    [Fact]
    public void LastDayOfYearTest()
    {
        var dateTimeService = new DateTimeService();
        Assert.Equal(DateTime.Parse("2025-12-31 21:00:00"), dateTimeService.LastDayOfYear(DateTime.Parse("2025-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2024-12-31 21:00:00"), dateTimeService.LastDayOfYear(DateTime.Parse("2024-02-05 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-12-31 21:00:00"), dateTimeService.LastDayOfYear(DateTime.Parse("2025-03-31 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-12-31 21:00:00"), dateTimeService.LastDayOfYear(DateTime.Parse("2025-04-12 21:00:00")));
        Assert.Equal(DateTime.Parse("2025-12-31 21:00:00"), dateTimeService.LastDayOfYear(DateTime.Parse("2025-12-31 21:00:00")));
    }
}