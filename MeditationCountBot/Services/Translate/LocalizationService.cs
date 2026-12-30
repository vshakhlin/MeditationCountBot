namespace MeditationCountBot.Services.Translate;

public class LocalizationService : ILocalizationService
{
    public const string RU_LANGUAGE = "ru";
    public const string EN_LANGUAGE = "en";
    
    private static readonly Dictionary<string, Dictionary<string, string>> LanguageDictionaries =
        new Dictionary<string, Dictionary<string, string>>()
        {
            {
                RU_LANGUAGE, RuDict.Dict
            },
            {
                EN_LANGUAGE, EnDict.Dict
            },
        }; 


    public string GetTranslateText(string language, string text, params object[] parameters)
    {
        if (!LanguageDictionaries.ContainsKey(language))
        {
            language = RU_LANGUAGE;
        }

        if (!LanguageDictionaries[language].ContainsKey(text))
        {
            return text;            
        }
        
        return string.Format(LanguageDictionaries[language][text], parameters);
    }
}