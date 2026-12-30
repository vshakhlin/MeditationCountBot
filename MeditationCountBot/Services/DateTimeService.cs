namespace MeditationCountBot.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime GetDateTimeUtcNow()
    {
        return DateTime.UtcNow;
    }
    
    public DateTime GetDateTimeNow(TimeSpan timeZone)
    {
        return DateTime.UtcNow.AddHours(timeZone.Hours).AddMinutes(timeZone.Minutes);
    }
    
    public DateTime GetDateTimeWithOffset(DateTime value, TimeSpan timeZone)
    {
        return value.AddHours(timeZone.Hours).AddMinutes(timeZone.Minutes);
    }
    
    public DateTime StartDayTime(DateTime value)
    {
        return new DateTime(value.Year, value.Month, value.Day, 0, 0, 0);
    }
    
    public DateTime EndDayTime(DateTime value)
    {
        return new DateTime(value.Year, value.Month, value.Day, 23, 59, 59);
    }
    
    public DateTime FirstDayOfWeek(DateTime value)
    {
        int diff = (7 + (value.DayOfWeek - DayOfWeek.Monday)) % 7;
        var newValue = value.AddDays(-1 * diff).Date;
        return CopyTime(value, newValue);
    }
    
    public DateTime LastDayOfWeek(DateTime value)
    {
        int diff = (7 - (int)value.DayOfWeek) % 7;
        var newValue = value.AddDays(1 * diff).Date;
        return CopyTime(value, newValue);
    }
    
    public DateTime FirstDayOfMonth(DateTime value)
    {
        var newValue = new DateTime(value.Year, value.Month, 1);
        return CopyTime(value, newValue);
    }
    
    public DateTime LastDayOfMonth(DateTime value)
    {
        var newValue = new DateTime(value.Year, value.Month, DaysInMonth(value));
        return CopyTime(value, newValue);
    }
    
    public DateTime FirstDayOfYear(DateTime value)
    {
        var newValue = new DateTime(value.Year, 1, 1);
        return CopyTime(value, newValue);
    }
    
    public DateTime LastDayOfYear(DateTime value)
    {
        var newValue = new DateTime(value.Year, 12, 31);
        return CopyTime(value, newValue);
    }
    
    private int DaysInMonth(DateTime value)
    {
        return DateTime.DaysInMonth(value.Year, value.Month);
    }
    
    private int DaysInYear(DateTime value)
    {
        return value.Year % 4 == 0 ? 366 : 365;
    }
    
    private DateTime CopyTime(DateTime sourceValue, DateTime destValue)
    {
        return destValue.AddHours(sourceValue.Hour).AddMinutes(sourceValue.Minute).AddSeconds(sourceValue.Second);
    }
}