namespace MeditationCountBot.Services;

public interface IDateTimeService
{
    DateTime GetDateTimeUtcNow();

    DateTime GetDateTimeNow(TimeSpan timeZone);

    DateTime GetDateTimeWithOffset(DateTime value, TimeSpan timeZone);

    DateTime StartDayTime(DateTime value);
    DateTime EndDayTime(DateTime value);
    
    DateTime FirstDayOfWeek(DateTime value);
    DateTime LastDayOfWeek(DateTime value);
    DateTime FirstDayOfMonth(DateTime value);
    DateTime LastDayOfMonth(DateTime value);
    DateTime FirstDayOfYear(DateTime value);
    DateTime LastDayOfYear(DateTime value);
}