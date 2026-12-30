using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Tests;

public class LocalicationServiceTests
{
    [Fact]
    public void LocalizationBaseTest()
    {
        var localizationService = new LocalizationService();

        var ruText = localizationService.GetTranslateText(LocalizationService.RU_LANGUAGE, "ContinuesDays", 10, "дней");
        var enText = localizationService.GetTranslateText(LocalizationService.EN_LANGUAGE, "ContinuesDays", 10, "days");
        Assert.Equal("\n\nМедитируют 10 дней подряд:", ruText);
        Assert.Equal("\n\nMeditate for 10 days in a row:", enText);
    }
}