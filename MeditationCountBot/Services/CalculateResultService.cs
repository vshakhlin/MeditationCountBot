using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Telegram;

namespace MeditationCountBot.Services;

public class CalculateResultService : ICalculateResultService
{
    private readonly ITelegramMessageSender _messageSender;
    private readonly IMessageFormer _messageFormer;
    private readonly ICalculateContinuouslyService _calculateContinuouslyService;
    private readonly IDateTimeService _dateTimeService;
    private readonly ISessionRecordRepository _sessionRecordRepository;
    private readonly IDatabaseCachedService _databaseCachedService;
    private readonly IChatRepository _chatRepository;
    private readonly IChatUserRepository _chatUserRepository;
    private readonly ILogger<CalculateResultService> _logger;
    
    public CalculateResultService(
        IMessageFormer messageFormer,
        ITelegramMessageSender messageSender,
        ICalculateContinuouslyService calculateContinuouslyService,
        IDateTimeService dateTimeService,
        ILogger<CalculateResultService> logger,
        ISessionRecordRepository sessionRecordRepository,
        IDatabaseCachedService databaseCachedService,
        IChatRepository chatRepository,
        IChatUserRepository chatUserRepository)
    {
        _messageFormer = messageFormer;
        _messageSender = messageSender;
        _calculateContinuouslyService = calculateContinuouslyService;
        _dateTimeService = dateTimeService;
        _logger = logger;
        _sessionRecordRepository = sessionRecordRepository;
        _databaseCachedService = databaseCachedService;
        _chatRepository = chatRepository;
        _chatUserRepository = chatUserRepository;
    }
    
    public async Task<Dictionary<string, string>> CalculateTotalResultsAndSend(bool sendMessage = false)
    {
        _logger.LogInformation($"Start calculation {_dateTimeService.GetDateTimeUtcNow()}");

        var results = new Dictionary<string, string>();
        var chats = await _chatRepository.ListAllWithUsersAsync();
        _logger.LogInformation($"Count: {chats.Count}");
        foreach (var chat in chats)
        {
            // var nowWIthTimeZone = DateTime.Parse("2026-10-20 00:01:00");
            var nowWIthTimeZone = _dateTimeService.GetDateTimeNow(chat.TimeZone);
            if (nowWIthTimeZone.Hour != 0)
            {
                continue;
            }
            
            var nowUtc = _dateTimeService.GetDateTimeUtcNow();
            // var nowUtc = DateTime.Parse("2026-10-19 21:01:00");
            var chatId = _databaseCachedService.TryGetChatId(chat.ChatId);
            var totalTodayTime = await _sessionRecordRepository.TotalTodayMinutesForChat(
                chatId,
                nowUtc.AddMinutes(-nowUtc.Minute).AddSeconds(-nowUtc.Second));

            var hasAnyMinutesToday = totalTodayTime.TotalMinutes > 0;

            _calculateContinuouslyService.CalculateContinuouslyDays(chat.Users, nowWIthTimeZone, chat.TimeZone);
            var message = _messageFormer.CreateMessage(chat, totalTodayTime);
            _logger.LogInformation(message);
            
            chat.TotalTime += totalTodayTime;
            chat.YesterdayTime = totalTodayTime;
            if (totalTodayTime > chat.BestTime)
            {
                chat.BestTime = totalTodayTime;
            }
            
            await _chatRepository.SaveAsync();
            
            _logger.LogInformation("SAVED");

            if (sendMessage && hasAnyMinutesToday)
            {
                var sendResult = await _messageSender.SendMessage(
                    chat.ChatId.ToString(),
                    message,
                    null,
                    chat.MessageThreadId,
                    new CancellationToken());
                _logger.LogInformation($"SEND: {sendResult.IsSuccess}");
                
                var sendResultMessage = "";
                if (!string.IsNullOrEmpty(sendResult.ErrorMessage))
                {
                    sendResultMessage = $"Error: {sendResult.ErrorMessage}";
                }
                else
                {
                    sendResultMessage = $"Send {chat.ChatId} at {_dateTimeService.GetDateTimeUtcNow()}";
                }
            
                _logger.LogInformation(sendResultMessage);
            }

            if (hasAnyMinutesToday)
            {
                results.Add(chat.ChatId.ToString(), message);
            }
        }

        return results;
    }
    
    public async Task UpdateTotalTimes()
    {
        var chatUsers = await _chatUserRepository.ListAllAsync();
        var hasDiff = false;
        foreach (var chatUser in chatUsers)
        {
            var totalTimeSeconds = await _sessionRecordRepository.SumRecordsAsync(chatUser.ChatId, chatUser.UserId);
            var totalTime = TimeSpan.FromSeconds(totalTimeSeconds);
            if (totalTime != chatUser.TotalTime)
            {
                _logger.LogWarning($"DIFF TOTAL TIME! ChatId {chatUser.ChatId} UserId {chatUser.UserId} UserTime: {chatUser.TotalTime.TotalMinutes} RecordsTime: {totalTime.TotalMinutes}");
                chatUser.TotalTime = totalTime;
                
                hasDiff = true;
            }
        }

        if (hasDiff)
        {
            await _chatRepository.SaveAsync();
        }
    }
}