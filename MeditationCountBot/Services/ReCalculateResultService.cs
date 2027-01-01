using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public class ReCalculateResultService(
    IChatRepository chatRepository,
    IDateTimeService dateTimeService,
    ILogReader logReader,
    ILogger<ReCalculateResultService> logger)
    : IReCalculateResultService
{
    public async Task<List<string>> ReCalculate(string logFile, DateTime date)
    {
        logger.LogInformation($"Start recalculation {dateTimeService.GetDateTimeUtcNow()}");

        var updateMessages = logReader.ReadLogs(LogReader.LogsPath, logFile);
        var chats = await chatRepository.ListAllWithUsersAsync();
        var results = new List<string>();
        var hasChanges = false;
        logger.LogInformation($"Count: {chats.Count}");

        foreach (var chat in chats)
        {
            var tempParticipantDict = new Dictionary<long, DateTime>();
            foreach (var chatUser in chat.Users)
            {
                if (chatUser.BackupContinuouslyDays <= 0)
                {
                    continue;
                }

                if (chatUser.ContinuouslyDays - 1 == chatUser.BackupContinuouslyDays)
                {
                    continue;
                }

                if (chatUser.BackupLastMeditation > date)
                {
                    tempParticipantDict[chatUser.User.UserId] = chatUser.BackupLastMeditation;
                }

                chatUser.LastMeditation = chatUser.BackupLastMeditation;
                chatUser.ContinuouslyDays = chatUser.BackupContinuouslyDays;

                var updatedMessages = updateMessages.Where(m =>
                    m.EditDate == null &&
                    m.Chat.Id == chat.ChatId &&
                    m.From != null &&
                    m.From.Id == chatUser.User.UserId &&
                    m.Date < date).ToList();

                var editedMessages = updateMessages.Where(m =>
                    m.EditDate != null &&
                    m.Chat.Id == chat.ChatId &&
                    m.From != null &&
                    m.From.Id == chatUser.User.UserId &&
                    m.Date < date).ToList();

                foreach (var message in updatedMessages)
                {
                    ParseTextMessage(chatUser, message, date);
                }

                foreach (var message in editedMessages)
                {
                    ParseTextMessage(chatUser, message, date);
                }

                if (chatUser.LastMeditation.Date == date.Date)
                {
                    chatUser.ContinuouslyDays += 1;
                }
                else if (chatUser.LastMeditation.Date < date.Date)
                {
                    chatUser.ContinuouslyDays = 0;
                }

                if (chatUser.ContinuouslyDays > chatUser.BestContinuouslyDays)
                {
                    chatUser.BestContinuouslyDays = chatUser.ContinuouslyDays;
                }

                hasChanges = true;
            }

            foreach (var chatUser in chat.Users)
            {
                if (tempParticipantDict.TryGetValue(chatUser.User.UserId, out var lastTime))
                {
                    chatUser.LastMeditation = lastTime;
                }
            }

            results.Add(chat.ChatId.ToString());
        }

        if (hasChanges)
        {
            await chatRepository.SaveAsync();
        }

        return results;
    }

    private void ParseTextMessage(ChatUserModel chatUser, Message message, DateTime date)
    {
        if (message.Date > date)
        {
            return;
        }

        var text = message.Text;
        if (string.IsNullOrEmpty(message.Text))
        {
            text = message.Caption;
        }

        var time = TimeParserHelper.ParseTime(text);

        if (time != TimeSpan.Zero)
        {
            chatUser.LastMeditation = message.Date;
        }
    }
}
