using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public class DatabaseSaveService(
    ILogger<DatabaseSaveService> logger,
    IChatRepository chatRepository,
    IUserRepository userRepository,
    IChatUserRepository chatUserRepository,
    ISessionRecordRepository sessionRecordRepository,
    IDatabaseCachedService databaseCachedService) : IDatabaseSaveService
{
    public async Task FillExisting()
    {
        var chats = await chatRepository.ListAllReadOnlyAsync();
        foreach (var chat in chats)
        {
            databaseCachedService.TryAddChat(chat.ChatId, chat.Id);
        }

        var users = await userRepository.ListAllReadOnlyAsync();
        foreach (var user in users)
        {
            databaseCachedService.TryAddUser(user.UserId, user.Id);
        }

        var chatUsers = await chatUserRepository.ListAllReadOnlyAsync();
        foreach (var chatUser in chatUsers)
        {
            databaseCachedService.TryAddChatUser($"{chatUser.ChatId}_{chatUser.UserId}", chatUser.Id);
        }
    }

    public async Task<ChatModel?> GetOrCreateChat(Chat chat)
    {
        if (databaseCachedService.IsEmpty())
        {
            await FillExisting();
        }

        if (!databaseCachedService.ContainsChat(chat.Id))
        {
            var newChat = await CreateNewChat(chat);
            databaseCachedService.TryAddChat(chat.Id, newChat.Id);
            return newChat;
        }

        var chatId = databaseCachedService.TryGetChatId(chat.Id);

        return await chatRepository.GetByIdAsync(chatId);
    }

    public async Task ReSaveSessionRecordAndUpdateChatUser(Message message, TimeSpan currentTime, TimeSpan diffTime)
    {
        var (chat, chatUser) = await GetChatAndUser(message);
        
        if (chat == null || chatUser == null) 
            return;
        
        await UpsertSessionRecord(chat.Id, chatUser.UserId, message.MessageId, currentTime, null);
        
        logger.LogInformation($"RESAVE BEFORE: {chatUser.ChatId} - {chatUser.UserId} - {chatUser.TotalTime} ({chatUser.TotalTime.TotalMinutes}) - {diffTime} ({diffTime.TotalMinutes})");
        chatUser.TotalTime += diffTime;
        logger.LogInformation($"RESAVE AFTER: {chatUser.TotalTime} ({chatUser.TotalTime.TotalMinutes})");
        // don't change LastMeditation date we allow only change time but not message date
        await chatUserRepository.SaveAsync();
    }

    public async Task SaveSessionRecordAndUpdateChatUser(Message message, TimeSpan sessionDuration)
    {
        var (chat, chatUser) = await GetChatAndUser(message);
        
        if (chat == null || chatUser == null) 
            return;
        
        await UpsertSessionRecord(chat.Id, chatUser.UserId, message.MessageId, sessionDuration, message.Date);

        logger.LogInformation($"BEFORE: {chatUser.ChatId} - {chatUser.UserId} - {chatUser.TotalTime} ({chatUser.TotalTime.TotalMinutes}) - {sessionDuration} ({sessionDuration.TotalMinutes})");
        chatUser.TotalTime += sessionDuration;
        logger.LogInformation($"AFTER: {chatUser.TotalTime} ({chatUser.TotalTime.TotalMinutes})");
        chatUser.LastMeditation = message.Date;

        await chatUserRepository.SaveAsync();

        if (message.MessageThreadId != null && chat.MessageThreadId != message.MessageThreadId)
        {
            chat.MessageThreadId = message.MessageThreadId;
            await chatRepository.SaveAsync();
        }
    }
    
    public async Task<bool> SaveSessionRecordPreviousDay(Message message, TimeSpan previousDaySessionTime)
    {
        var (chat, chatUser) = await GetChatAndUser(message);
        
        if (chat == null || chatUser == null) 
            return false;

        if ((message.Date - chatUser.BackupLastMeditation).TotalHours > 48)
        {
            return false;
        }

        await UpsertSessionRecord(chat.Id, chatUser.UserId, message.MessageId, previousDaySessionTime, message.Date.AddHours(-24));

        chatUser.TotalTime += previousDaySessionTime;
        chatUser.ContinuouslyDays = chatUser.BackupContinuouslyDays + 1; // restore continuously days
        if (chatUser.LastMeditation < chatUser.BackupLastMeditation)
        {
            chatUser.LastMeditation = chatUser.BackupLastMeditation; // restore Last Meditation date
        }

        await chatUserRepository.SaveAsync();

        return true;
    }

    public async Task<SessionRecordModel?> GetSessionRecordByMessageId(long telegramChatId, int messageId)
    {
        if (databaseCachedService.IsEmpty())
        {
            await FillExisting();
        }

        if (!databaseCachedService.ContainsChat(telegramChatId))
        {
            return null;
        }

        var chatId = databaseCachedService.TryGetChatId(telegramChatId);
        return await sessionRecordRepository.FirstOrDefaultReadOnlyAsync(s =>
            s.ChatId == chatId && s.MessageId == messageId);
    }

    public async Task SaveTimezoneSettingAsync(long? chatId, int timezone)
    {
        var chat = await chatRepository.FirstOrDefaultAsync(c => c.ChatId == chatId);
        if (chat != null)
        {
            chat.TimeZone = TimeSpan.FromHours(timezone);
            await chatRepository.SaveAsync();
        }
    }

    public async Task SaveLanguageSettingAsync(long? chatId, string language)
    {
        var chat = await chatRepository.FirstOrDefaultAsync(c => c.ChatId == chatId);
        if (chat != null)
        {
            chat.Language = language;
            await chatRepository.SaveAsync();
        }
    }

    private async Task<(ChatModel? chat, ChatUserModel? chatUser)> GetChatAndUser(Message message)
    {
        await CreateUserAndChatsIfNotExists(message);

        var chatId = databaseCachedService.TryGetChatId(message.Chat.Id);
        var userId = databaseCachedService.TryGetUserId(message.From.Id);
            
        var chat = await chatRepository.GetByIdAsync(chatId);
        var chatUser = await chatUserRepository.FirstOrDefaultAsync(c => c.ChatId == chatId && c.UserId == userId);
        
        return (chat, chatUser);
    }
    
    private async Task UpsertSessionRecord(int chatId, int userId, long messageId, TimeSpan sessionDuration, DateTime? recordedAt)
    {
        var sessionRecord = new SessionRecordModel()
        {
            ChatId = chatId,
            UserId = userId,
            CountSeconds = sessionDuration.TotalSeconds,
            MessageId = messageId,
        };

        // don't change recorded at if user edit message
        if (recordedAt != null)
        {
            sessionRecord.RecordedAt = recordedAt.Value; // Should be in UTC time
        }
        
        await sessionRecordRepository.UpsertAsync(sessionRecord, model => model.ChatId == chatId
                                                                          && model.UserId == userId
                                                                          && model.MessageId == messageId);
        await sessionRecordRepository.SaveAsync();
    }

    private async Task CreateUserAndChatsIfNotExists(Message message)
    {
        if (databaseCachedService.IsEmpty())
        {
            await FillExisting();
        }

        if (!databaseCachedService.ContainsChat(message.Chat.Id))
        {
            var newChat = await CreateNewChat(message.Chat);
            databaseCachedService.TryAddChat(message.Chat.Id, newChat.Id);
        }

        if (!databaseCachedService.ContainsUser(message.From.Id))
        {
            var newUserId = await CreateNewUser(message.From);
            databaseCachedService.TryAddUser(message.From.Id, newUserId);
        }

        var chatId = databaseCachedService.TryGetChatId(message.Chat.Id);
        var userId = databaseCachedService.TryGetUserId(message.From.Id);
        
        var chatUserKey = $"{chatId}_{userId}";
        if (!databaseCachedService.ContainsChatUser(chatUserKey))
        {
            var newChatUserId = await CreateNewChatUser(chatId, userId);
            databaseCachedService.TryAddChatUser(chatUserKey, newChatUserId);
        }
    }

    private async Task<int> CreateNewChatUser(int chatId, int userId)
    {
        var newChatUserModel = await chatUserRepository.AddAsync(new ChatUserModel()
        {
            ChatId = chatId,
            UserId = userId,
            ContinuouslyDays = 0,
            BestContinuouslyDays = 0,
            BackupContinuouslyDays = 0,
            TotalTime = TimeSpan.Zero,
            LastMeditation = DateTime.MinValue,
            BackupLastMeditation = DateTime.MinValue,
        });
        
        await chatUserRepository.SaveAsync();
        return newChatUserModel.Id;
    }

    private async Task<int> CreateNewUser(User from)
    {
        var newUserModel = await userRepository.AddAsync(new UserModel()
        {
            UserId = from.Id,
            FirstName = from.FirstName,
            LastName = from.LastName,
            Username = from.Username,
        });

        await userRepository.SaveAsync();
        return newUserModel.Id;
    }

    private async Task<ChatModel> CreateNewChat(Chat chat)
    {
        var newChatModel = await chatRepository.AddAsync(new ChatModel()
        {
            ChatId = chat.Id,
            Title = chat.Title,
            BestTime = TimeSpan.Zero,
            YesterdayTime = TimeSpan.Zero,
            TotalTime = TimeSpan.Zero,
            Language = "ru",
            TimeZone = TimeSpan.FromHours(3),
        });

        await chatRepository.SaveAsync();
        return newChatModel;
    }
}