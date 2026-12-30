using System.Collections.Concurrent;

namespace MeditationCountBot.Services;

public class DatabaseCachedService : IDatabaseCachedService
{
    private readonly ConcurrentDictionary<long, int> _alreadyExistsChats = new();
    private readonly ConcurrentDictionary<long, int> _alreadyExistsUsers = new();
    private readonly ConcurrentDictionary<string, int> _alreadyExistsChatUsers = new();
    
    public void TryAddChat(long chatId, int id)
    {
        _alreadyExistsChats.TryAdd(chatId, id);
    }

    public void TryAddUser(long userId, int id)
    {
        _alreadyExistsUsers.TryAdd(userId, id);
    }

    public void TryAddChatUser(string key, int id)
    {
        _alreadyExistsChatUsers.TryAdd(key, id);
    }

    public int TryGetChatId(long chatId)
    {
        _alreadyExistsChats.TryGetValue(chatId, out var id);
        return id;
    }

    public int TryGetUserId(long userId)
    {
        _alreadyExistsUsers.TryGetValue(userId, out var id);
        return id;
    }

    public bool ContainsChat(long chatId)
    {
        return _alreadyExistsChats.ContainsKey(chatId);
    }

    public bool ContainsUser(long userId)
    {
        return _alreadyExistsUsers.ContainsKey(userId);
    }

    public bool ContainsChatUser(string chatUserKey)
    {
        return _alreadyExistsChatUsers.ContainsKey(chatUserKey);
    }

    public bool IsEmpty()
    {
        return _alreadyExistsChats.IsEmpty || _alreadyExistsChatUsers.IsEmpty || _alreadyExistsChatUsers.IsEmpty;  
    }
}