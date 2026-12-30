namespace MeditationCountBot.Services;

public interface IDatabaseCachedService
{
    void TryAddChat(long chatId, int id);
    void TryAddUser(long userId, int id);
    void TryAddChatUser(string key, int id);
    int TryGetChatId(long chatId);
    int TryGetUserId(long userId);
    bool ContainsChat(long chatId);
    bool ContainsUser(long userId);
    bool ContainsChatUser(string chatUserKey);
    
    bool IsEmpty();
}