using MeditationCountBot.Services;
using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Tests;

public class PraiseAndCheerMessageTests
{
    [Fact]
    public void GetRandomPraiseMessageTest()
    {
        var localization = new LocalizationService();
        var praiseAndCheerMessage = new PraiseAndCheerMessage(localization);
        var messageRu = praiseAndCheerMessage.GetRandomPraiseMessage("ru");
        var messageEn = praiseAndCheerMessage.GetRandomPraiseMessage("en");
        Assert.NotNull(messageRu);
        Assert.NotNull(messageEn);
    }
    
    [Fact]
    public void GetRandomCheerMessageTest()
    {
        var localization = new LocalizationService();
        var praiseAndCheerMessage = new PraiseAndCheerMessage(localization);
        var messageRu = praiseAndCheerMessage.GetRandomCheerMessage("ru");
        var messageEn = praiseAndCheerMessage.GetRandomCheerMessage("en");
        Assert.NotNull(messageRu);
        Assert.NotNull(messageEn);
    }
}