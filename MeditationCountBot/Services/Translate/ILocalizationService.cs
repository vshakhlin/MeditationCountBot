namespace MeditationCountBot.Services.Translate;

public interface ILocalizationService
{
    string GetTranslateText(string language, string text, params object[] parameters);
}