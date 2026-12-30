using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeditationCountBot.Services;

public class SyncService(
    ILogReader logReader,
    IChatRepository chatRepository,
    IUserRepository userRepository,
    IChatUserRepository chatUserRepository,
    ISessionRecordRepository sessionRecordRepository) : ISyncService
{
    private readonly Dictionary<string, SessionRecordModel> _sessionRecordModels = new();
    private readonly Dictionary<long, int> _alreadyExistsChats = new();
    private readonly Dictionary<long, int> _alreadyExistsUsers = new();
    private readonly Dictionary<string, int> _alreadyExistsChatUsers = new();

    public async Task FillExisting(string logFile)
    {
        var chats = await chatRepository.ListAllReadOnlyAsync();
        foreach (var chat in chats)
        {
            _alreadyExistsChats.Add(chat.ChatId, chat.Id);
        }

        var users = await userRepository.ListAllReadOnlyAsync();
        foreach (var user in users)
        {
            _alreadyExistsUsers.Add(user.UserId, user.Id);
        }

        var chatUsers = await chatUserRepository.ListAllReadOnlyAsync();
        foreach (var chatUser in chatUsers)
        {
            _alreadyExistsChatUsers.Add($"{chatUser.ChatId}_{chatUser.UserId}", chatUser.Id);
        }
        
        var dateStr = logFile.Replace("log", string.Empty).Replace(".txt", string.Empty);
        dateStr = $"{dateStr.Substring(0, 4)}-{dateStr.Substring(4, 2)}-{dateStr.Substring(6, 2)}";
        var date = DateTime.Parse(dateStr);
        var sessionRecords = await sessionRecordRepository.ListReadOnlyAsync(s => s.RecordedAt > date.AddDays(-1));
        foreach (var sessionRecord in sessionRecords)
        {
            var user = users.First(u => u.Id == sessionRecord.UserId);
            var chat = chats.First(c => c.Id == sessionRecord.ChatId);
            var key = $"{chat.ChatId}_{user.UserId}_{sessionRecord.MessageId}";
            _sessionRecordModels.Add(key, sessionRecord);
        }
    }

    public async Task SyncLogs(string logFile)
    {
        var messages = logReader.ReadLogs(LogReader.LogsPath, logFile);
        foreach (var message in messages)
        {
            UpdateType type = UpdateType.Message;
            if (message.EditDate != null)
            {
                type = UpdateType.EditedMessage;
            }

            // if (message == null)
            // {
            //     continue;
            // }

            if (!_alreadyExistsChats.ContainsKey(message.Chat.Id))
            {
                var newChatId = await CreateNewChat(message.Chat);
                _alreadyExistsChats.Add(message.Chat.Id, newChatId);
            }

            if (!_alreadyExistsUsers.ContainsKey(message.From.Id))
            {
                var newUserId = await CreateNewUser(message.From);
                _alreadyExistsUsers.Add(message.From.Id, newUserId);
            }

            var chatUserKey = $"{_alreadyExistsChats[message.Chat.Id]}_{_alreadyExistsUsers[message.From.Id]}";
            if (!_alreadyExistsChatUsers.ContainsKey(chatUserKey))
            {
                var newChatUserId = await CreateNewChatUser(message);
                _alreadyExistsChatUsers.Add(chatUserKey, newChatUserId);
            }
            
            var sessionDuration = ParseTextMessage(message);
            var key = $"{message.Chat.Id}_{message.From.Id}_{message.MessageId}";
            
            if (sessionDuration != TimeSpan.Zero)
            {
                if (type == UpdateType.Message)
                {
                    if (!_sessionRecordModels.ContainsKey(key))
                    {
                        var newSessionRecordModel = await CreateNewSessionRecord(message, sessionDuration);
                        _sessionRecordModels.Add(key, newSessionRecordModel);
                    }
                }
                else if (type == UpdateType.EditedMessage)
                {
                    // var sessionRecord = await sessionRecordRepository.FirstOrDefaultAsync(m =>
                    //     m.MessageId == message.MessageId && m.ChatId == _alreadyExistsChats[message.Chat.Id]
                    //                                      && m.UserId == _alreadyExistsUsers[message.From.Id]);
                    if (_sessionRecordModels.ContainsKey(key))
                    {
                        var sessionRecord = _sessionRecordModels[key];
                        sessionRecord.CountSeconds = sessionDuration.TotalSeconds;
                        await sessionRecordRepository.SaveAsync();
                    }
                    else
                    {
                        // var newSessionRecordModel = await CreateNewSessionRecord(message, sessionDuration);
                        // _sessionRecordModels.Add(key, newSessionRecordModel);
                    }
                }
            }
            else
            {
                if (type == UpdateType.EditedMessage)
                {
                    // var sessionRecord =
                    //     await sessionRecordRepository.FirstOrDefaultAsync(m =>
                    //         m.MessageId == message.MessageId && m.ChatId == _alreadyExistsChats[message.Chat.Id]
                    //                                          && m.UserId == _alreadyExistsUsers[message.From.Id]);
                    if (_sessionRecordModels.ContainsKey(key))
                    {
                        var sessionRecord = _sessionRecordModels[key];
                        sessionRecord.CountSeconds = 0;
                        await sessionRecordRepository.SaveAsync();
                    }
                }
            }
        }
    }

    private TimeSpan ParseTextMessage(Message message)
    {
        var text = message.Text;
        if (string.IsNullOrEmpty(message.Text))
        {
            text = message.Caption;
        }

        var time = TimeParserHelper.ParseTime(text);

        return time;
    }

    private async Task<SessionRecordModel> CreateNewSessionRecord(Message message, TimeSpan sessionDuration)
    {
        var sessionRecord = await sessionRecordRepository.AddAsync(new SessionRecordModel()
        {
            ChatId = _alreadyExistsChats[message.Chat.Id],
            UserId = _alreadyExistsUsers[message.From.Id],
            CountSeconds = sessionDuration.TotalSeconds,
            MessageId = message.MessageId,
            RecordedAt = message.Date,
        });

        await sessionRecordRepository.SaveAsync();
        return sessionRecord;
    }

    private async Task<int> CreateNewChatUser(Message message)
    {
        var newChatUserModel = await chatUserRepository.AddAsync(new ChatUserModel()
        {
            ChatId = _alreadyExistsChats[message.Chat.Id],
            UserId = _alreadyExistsUsers[message.From.Id],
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

    private async Task<int> CreateNewChat(Chat chat)
    {
        var newChatModel = await chatRepository.AddAsync(new ChatModel()
        {
            ChatId = chat.Id,
            Title = chat.Title,
        });

        await chatRepository.SaveAsync();
        return newChatModel.Id;
    }
}