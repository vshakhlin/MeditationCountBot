using System.Text;
using MeditationCountBot.Data.Models;
using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Services;

public class MessageFormer : IMessageFormer
{
    private readonly ITimeFormatter _timeFormatter;
    private readonly IPraiseAndCheerMessage _praiseAndCheerMessage;
    private readonly ILocalizationService _localizationService;

    public MessageFormer(
        ITimeFormatter timeFormatter,
        IPraiseAndCheerMessage praiseAndCheerMessage,
        ILocalizationService localizationService)
    {
        _timeFormatter = timeFormatter;
        _praiseAndCheerMessage = praiseAndCheerMessage;
        _localizationService = localizationService;
    }

    public string CreateMessage(ChatModel chat, TimeSpan totalTodayTime)
    {
        var language = chat.Language;
        var sb = new StringBuilder(
            _localizationService.GetTranslateText(language, "TotalTime",
                totalTodayTime.TotalMinutes,
                totalTodayTime.Hours,
                _timeFormatter.HoursFormat(totalTodayTime.Hours, language),
                totalTodayTime.Minutes,
                _timeFormatter.MinutesFormat(totalTodayTime.Minutes, language)));

        if (chat.YesterdayTime != TimeSpan.Zero)
        {
            if (totalTodayTime > chat.BestTime)
            {
                sb.Append(
                    _localizationService.GetTranslateText(language, "NewRecord", totalTodayTime.TotalMinutes)
                );
            }
            else if (totalTodayTime > chat.YesterdayTime)
            {
                sb.Append(
                    _localizationService.GetTranslateText(
                        language,
                        "BetterThanYesterday",
                        totalTodayTime.TotalMinutes - chat.YesterdayTime.TotalMinutes,
                        _praiseAndCheerMessage.GetRandomPraiseMessage(language)));
            }
            else if (totalTodayTime < chat.YesterdayTime)
            {
                sb.Append(
                    _localizationService.GetTranslateText(
                        language,
                        "WorseThanYesterday",
                        chat.YesterdayTime.TotalMinutes - totalTodayTime.TotalMinutes,
                        _praiseAndCheerMessage.GetRandomCheerMessage(language)));
            }
        }

        int lastDays = int.MaxValue;
        foreach (var participantChat in chat.Users.OrderByDescending(p => p.ContinuouslyDays))
        {
            if (participantChat.ContinuouslyDays <= 1)
            {
                break;
            }
            if (lastDays != participantChat.ContinuouslyDays)
            {
                lastDays = participantChat.ContinuouslyDays;
                sb.Append(_localizationService.GetTranslateText(
                    language,
                    "ContinuesDays",
                    lastDays,
                    _timeFormatter.DaysFormat(lastDays, language)));
            }
            sb.Append($"\n \\- {FormatName(language, participantChat.User, participantChat.TotalTime.TotalMinutes)}"); 
            
        }

        return sb.ToString();
    }
    
    private string FormatName(string language, UserModel user, double totalTimeMinutes)
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(user.FirstName))
        {
            sb.Append(user.FirstName);
        }
        
        if (!string.IsNullOrEmpty(user.LastName))
        {
            sb.Append(' ').Append(user.LastName);
        }
        
        if (!string.IsNullOrEmpty(user.Username))
        {
            sb.Append(" (@").Append(user.Username).Append(")");
        }
        
        sb.Append(' ').Append(
            _localizationService.GetTranslateText(
                language,
                "TotalUserTime",
                totalTimeMinutes));

        return MarkdownHelper.Escape(sb.ToString());
    }
    
}