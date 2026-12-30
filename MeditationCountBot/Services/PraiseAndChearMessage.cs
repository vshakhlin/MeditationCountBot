using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Services;

public class PraiseAndCheerMessage(ILocalizationService localizationService) : IPraiseAndCheerMessage
{
    private static readonly List<string> PraiseMessages = new List<string>() { "Praise1", "Praise2", "Praise3", "Praise4" };
    private static readonly List<string> CheerMessages = new List<string>() { "Cheer1", "Cheer2", "Cheer3" };

    public string GetRandomPraiseMessage(string lang)
    {
        return localizationService.GetTranslateText(lang, PraiseMessages[GetRandomIndex(PraiseMessages.Count)]);
    }
    
    public string GetRandomCheerMessage(string lang)
    {
        return localizationService.GetTranslateText(lang, CheerMessages[GetRandomIndex(CheerMessages.Count)]);
    }

    private int GetRandomIndex(int maxCount)
    {
        Random rnd = new Random();
        return rnd.Next(0, maxCount);
    }
}