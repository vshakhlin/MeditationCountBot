namespace MeditationCountBot.Services;

public interface ITimeFormatter
{
    string DaysFormat(int days, string lang);

    string HoursFormat(int hours, string lang);

    string MinutesFormat(int minutes, string lang);
}