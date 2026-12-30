using MeditationCountBot.Services;
using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Tests;

public class TimeFormatterTest
{
    [Fact]
    public void DaysTest()
    {
        var localization = new LocalizationService();
        var timeFormatter = new TimeFormatter(localization);
        var lang = LocalizationService.RU_LANGUAGE;
        Assert.Equal("день", timeFormatter.DaysFormat(1, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(2, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(3, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(4, lang));
        for (var i = 5; i <= 20; i++)
        {
            Assert.Equal("дней", timeFormatter.DaysFormat(i, lang));
        }
        
        Assert.Equal("день", timeFormatter.DaysFormat(21, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(22, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(23, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(24, lang));
        
        for (var i = 25; i <= 30; i++)
        {
            Assert.Equal("дней", timeFormatter.DaysFormat(i, lang));
        }
        
        Assert.Equal("дней", timeFormatter.DaysFormat(100, lang));
        Assert.Equal("день", timeFormatter.DaysFormat(101, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(102, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(103, lang));
        Assert.Equal("дня", timeFormatter.DaysFormat(104, lang));
        Assert.Equal("дней", timeFormatter.DaysFormat(105, lang));
    }
    
    [Fact]
    public void HoursTest()
    {
        var localization = new LocalizationService();
        var timeFormatter = new TimeFormatter(localization);
        var lang = LocalizationService.RU_LANGUAGE;
        Assert.Equal("час", timeFormatter.HoursFormat(1, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(2, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(3, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(4, lang));
        for (var i = 5; i <= 20; i++)
        {
            Assert.Equal("часов", timeFormatter.HoursFormat(i, lang));
        }
        
        Assert.Equal("час", timeFormatter.HoursFormat(21, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(22, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(23, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(24, lang));
        
        for (var i = 25; i <= 30; i++)
        {
            Assert.Equal("часов", timeFormatter.HoursFormat(i, lang));
        }
        
        Assert.Equal("часов", timeFormatter.HoursFormat(100, lang));
        Assert.Equal("час", timeFormatter.HoursFormat(101, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(102, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(103, lang));
        Assert.Equal("часа", timeFormatter.HoursFormat(104, lang));
        Assert.Equal("часов", timeFormatter.HoursFormat(105, lang));
    }
    
    [Fact]
    public void MinutesTest()
    {
        var localization = new LocalizationService();
        var timeFormatter = new TimeFormatter(localization);
        var lang = LocalizationService.RU_LANGUAGE;
        Assert.Equal("минута", timeFormatter.MinutesFormat(1, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(2, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(3, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(4, lang));
        for (var i = 5; i <= 20; i++)
        {
            Assert.Equal("минут", timeFormatter.MinutesFormat(i, lang));
        }
        
        Assert.Equal("минута", timeFormatter.MinutesFormat(21, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(22, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(23, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(24, lang));
        
        for (var i = 25; i <= 30; i++)
        {
            Assert.Equal("минут", timeFormatter.MinutesFormat(i, lang));
        }
        
        Assert.Equal("минут", timeFormatter.MinutesFormat(100, lang));
        Assert.Equal("минута", timeFormatter.MinutesFormat(101, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(102, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(103, lang));
        Assert.Equal("минуты", timeFormatter.MinutesFormat(104, lang));
        Assert.Equal("минут", timeFormatter.MinutesFormat(105, lang));
    }
}