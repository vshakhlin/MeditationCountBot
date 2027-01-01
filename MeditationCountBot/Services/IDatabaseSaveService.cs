using MeditationCountBot.Data.Models;
using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public interface IDatabaseSaveService
{
    Task FillExisting();
    Task<ChatModel?> GetOrCreateChat(Chat chat);
    Task SaveSessionRecordAndUpdateChatUser(Message message, TimeSpan time);
    
    Task ReSaveSessionRecordAndUpdateChatUser(Message editedMessage, TimeSpan currentTime, TimeSpan diffTime);
    
    Task<SessionRecordModel?> GetSessionRecordByMessageId(long telegramChatId, int messageId);

    Task<bool> SaveSessionRecordPreviousDay(Message message, TimeSpan previousDaySessionTime);

    Task SaveTimezoneSettingAsync(long? chatId, int timezone);

    Task SaveLanguageSettingAsync(long? chatId, string language);
}