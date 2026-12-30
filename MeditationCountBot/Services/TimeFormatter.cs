using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Services;

public class TimeFormatter(ILocalizationService localizationService) : ITimeFormatter
{
    public string DaysFormat(int days, string lang)
    {
        return TimeUnitFormat(days, lang, DayFormat);
    }
    
    public string HoursFormat(int hours, string lang)
    {
        return TimeUnitFormat(hours, lang, HourFormat);
    }
    
    public string MinutesFormat(int minutes, string lang)
    {
        return TimeUnitFormat(minutes, lang, MinuteFormat);
    }
    
    private string TimeUnitFormat(int timeUnit, string lang, Func<int, string, string> formatter)
    {
        if (lang == LocalizationService.RU_LANGUAGE)
        {
            if (timeUnit > 4)
            {
                if (timeUnit > 20)
                {
                    var lastDigit = timeUnit % 10;
                    return formatter(lastDigit, lang);
                }
            }
        }

        return formatter(timeUnit, lang);
        
    }

    private string DayFormat(int days, string lang)
    {
        switch (days)
        {
            case 1:
                return localizationService.GetTranslateText(lang, "Day");
            case 2:
            case 3:
            case 4:
                return localizationService.GetTranslateText( lang, "FewDays");;
            default:
                return localizationService.GetTranslateText(lang, "Days");;
        }
    }
    
    private string HourFormat(int hours, string lang)
    {
        switch (hours)
        {
            case 1:
                return localizationService.GetTranslateText(lang, "Hour");
            case 2:
            case 3:
            case 4:
                return localizationService.GetTranslateText(lang, "FewHours");
            default:
                return localizationService.GetTranslateText(lang, "Hours");
        }
    }
    
    private string MinuteFormat(int minutes, string lang)
    {
        switch (minutes)
        {
            case 1:
                return localizationService.GetTranslateText(lang, "Minute");
            case 2:
            case 3:
            case 4:
                return localizationService.GetTranslateText(lang, "FewMinutes");
            default:
                return localizationService.GetTranslateText(lang, "Minutes");
        }
    }
}