using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Dto;
using MeditationCountBot.Services.Translate;

namespace MeditationCountBot.Services;

public class MigrationService : IMigrationService
{
    private readonly IJsonLoader _jsonLoader;
    private readonly IChatRepository _chatRepository;
    private readonly IUserRepository _userRepository;
    private readonly IChatUserRepository _chatUserRepository;
    private readonly ISessionRecordRepository _sessionRecordRepository;
    private readonly ILogger<MigrationService> _logger;

    public MigrationService(
        IJsonLoader jsonLoader,
        IChatRepository chatRepository, 
        ILogger<MigrationService> logger,
        IUserRepository userRepository,
        IChatUserRepository chatUserRepository,
        ISessionRecordRepository sessionRecordRepository)
    {
        _jsonLoader = jsonLoader;
        _chatRepository = chatRepository;
        _logger = logger;
        _userRepository = userRepository;
        _chatUserRepository = chatUserRepository;
        _sessionRecordRepository = sessionRecordRepository;
    }

    public async Task Migrate()
    {
        var dict = await _jsonLoader.LoadAllJsons<CounterDto>(JsonLoader.ChatsPath);
        foreach (var counter in dict.Values)
        {
            if (counter.Settings == null)
            {
                counter.Settings = new SettingsDto()
                {
                    TimeZone = TimeSpan.FromHours(3),
                };
            }

            if (counter.Total == TimeSpan.Zero)
            {
                foreach (var participant in counter.Participants)
                {
                    counter.Total += participant.Total;
                }
            }
            
            await _jsonLoader.SaveToJsonAsync(counter.ChatId, counter, JsonLoader.ChatsPath, false);
        }
    }
    
    public async Task<List<string>> MigrateJsonToDatabase()
    {
        var results = new List<string>();
        var dict = await _jsonLoader.LoadAllJsons<CounterDto>(JsonLoader.ChatsPath);
        var chats = await _chatRepository.ListAllWithUsersAsync();
        foreach (var counter in dict.Values)
        {
            var chat = chats.FirstOrDefault(c => c.ChatId.ToString() == counter.ChatId);
            if (chat == null)
            {
                chat = await CreateChatModel(counter);

                foreach (var participant in counter.Participants)
                {
                    var chatUser = chat.Users.FirstOrDefault(c => c.User.UserId == participant.Id);

                    if (chatUser == null)
                    {
                        var user = await _userRepository.FirstOrDefaultReadOnlyAsync(u => u.UserId == participant.Id);
                        if (user == null)
                        {
                            user = await CreateUserModel(participant);
                        }

                        await CreateChatUserModel(user, chat, participant);
                    }
                }

                continue;
            }
            
            chat.YesterdayTime = counter.Yesterday;
            chat.BestTime = counter.Best;
            chat.TotalTime = counter.Total;
            chat.TimeZone = counter.Settings.TimeZone;
            chat.Language = "ru";
            
            foreach (var participant in counter.Participants)
            {
                var chatUser = chat.Users.FirstOrDefault(c => c.User.UserId == participant.Id);
                
                if (chatUser == null)
                {
                    var user = await _userRepository.FirstOrDefaultReadOnlyAsync(u => u.UserId == participant.Id);
                    if (user == null)
                    {
                        user = await CreateUserModel(participant);
                    }

                    await CreateChatUserModel(user, chat, participant);
                    
                    continue;
                }
                
                chatUser.TotalTime = participant.Total;
                chatUser.ContinuouslyDays = participant.ContinuouslyDays;
                chatUser.BestContinuouslyDays = participant.BestContinuouslyDays;
                chatUser.LastMeditation = participant.LastMeditation;
                chatUser.BackupLastMeditation = participant.LastMeditation;
                chatUser.BackupContinuouslyDays = participant.ContinuouslyDays;
            }
            
            
            
            _logger.LogInformation($"Success update chat by id {counter.ChatId}");
            results.Add($"Success update chat by id {counter.ChatId}");
        }
        await _chatRepository.SaveAsync();

        return results;
    }

    public async Task<List<string>> GetTotalTimes()
    {
        var localization = new LocalizationService();
        
        var res = await _chatUserRepository.ListAsync(model => model.ChatId == 160);
        return res.OrderByDescending(u => u.LastMeditation).Select(cu => localization.GetTranslateText(
            "ru",
            "TotalUserTime",
            cu.TotalTime.TotalMinutes)).ToList();
    }
    
    public async Task<string> UpdateTotalTimes()
    {
        var chatUsers = await _chatUserRepository.ListAllAsync();
        foreach (var chatUser in chatUsers)
        {
            var totalTimeSeconds = await _sessionRecordRepository.SumRecordsAsync(chatUser.ChatId, chatUser.UserId);
            chatUser.TotalTime = TimeSpan.FromSeconds(totalTimeSeconds);
        }
        await _chatRepository.SaveAsync();
        
        return "success";
    }

    private async Task<ChatModel> CreateChatModel(CounterDto counter)
    {
        var chat = await _chatRepository.AddAsync(new ChatModel()
        {
            ChatId = long.Parse(counter.ChatId),
            YesterdayTime = counter.Yesterday,
            BestTime = counter.Best,
            TotalTime = counter.Total,
            TimeZone = counter.Settings.TimeZone,
            Language = "ru",
        });

        await _chatRepository.SaveAsync();
        return chat;
    }

    private async Task CreateChatUserModel(UserModel user, ChatModel chat, ParticipantDto participant)
    {
        await _chatUserRepository.AddAsync(new ChatUserModel()
        {
            UserId = user.Id,
            ChatId = chat.Id,
            TotalTime = participant.Total,
            ContinuouslyDays = participant.ContinuouslyDays,
            BestContinuouslyDays = participant.BestContinuouslyDays,
            LastMeditation = participant.LastMeditation,
            BackupLastMeditation = participant.LastMeditation,
            BackupContinuouslyDays = participant.ContinuouslyDays,                        
        });
        await _chatUserRepository.SaveAsync();
    }

    private async Task<UserModel> CreateUserModel(ParticipantDto participant)
    {
        var userModel = await _userRepository.AddAsync(new UserModel()
        {
            UserId = participant.Id,
            FirstName = participant.FirstName,
            LastName = participant.LastName,
            Username = participant.Username,
        });

        await _userRepository.SaveAsync();
        return userModel;
    }
}