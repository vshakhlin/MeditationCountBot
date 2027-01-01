namespace MeditationCountBot.Services.Translate;

public class EnDict
{
    public static Dictionary<string, string> Dict = new Dictionary<string, string>()
    {
        { "Settings.SavedSuccess", "Settings saved successfully" },
        { "Settings.SupportedLanguage", "Supported languages: ru, en" },
        { "Settings.SupportedTimezone", "Supported timezone diapason between -12 and 12" },
        { "InstructionMessage", "Hello, I'm a bot \\- that sums up the meditation time of chat participants\\!\n\nJust write \\+ and your number of meditation minutes in this chat, for example: \\+15, \\+30, \\+60, etc\\.\nOnce a day at the end of the day, I will send statistics:\n\n\"Total meditation time 202 \\(3 hours 22 minutes\\)\\. Keep it up\"\n\nI will also provide a list of participants who meditate without breaks:\n\n\"Meditating for 10 consecutive days:\n \\- Alexander \nMeditating for 2 consecutive days:\n \\- Marina\"\nand so on\\. \n\nIf you forgot to log your meditation but want to avoid resetting your streak, you can use the command \\/prev \\+your number of minutes \\- this will record the time for the previous day\\. \n\nI hope this will help you on your journey and motivate you to continue your practice❤️🙏 \n_\\(for questions, suggestions, or just to say thanks, message me privately @vshakhlin\\)_" },
        { "TotalTime", "Total meditation time is {0} \\({1} {2} {3} {4}\\)" },
        { "NewRecord", "\nCongratulations\\! We have a new record {0}" },
        { "BetterThanYesterday", "\n{0} minutes better than yesterday\\. {1}" },
        { "WorseThanYesterday", "\n{0} minutes less than yesterday\\. {1}" },
        { "ContinuesDays", "\n\nMeditate for {0} {1} in a row:" },
        { "Prev.Success", "The time for the previous day was successfully recorded" },
        { "Prev.MoreThan48Hours", "The time was not recorded, more than 48 hours has passed since the last recording." },
        { "Prev.NotSetTime", "No time entered" },
        { "Praise1", "Keep it up\\! ❤️" },
        { "Praise2", "You are the best\\! ❤️" },
        { "Praise3", "Keep up the good work\\! ❤️" },
        { "Praise4", "You are on the right track\\! ❤️" },
        { "Cheer1", "Don't give up\\! 🙏" },
        { "Cheer2", "The main thing is stability\\! 🙏" },
        { "Cheer3", "Just keep going\\! 🙏" },
        { "TotalUserTime", "Total: {0} minutes" },
        { "Day", "day" },
        { "FewDays", "days" },
        { "Days", "days" },
        { "Hour", "hour" },
        { "FewHours", "hours" },
        { "Hours", "hours" },
        { "Minute", "minute" },
        { "FewMinutes", "minutes" },
        { "Minutes", "minutes" },
    };
}