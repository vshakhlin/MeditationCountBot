using System.Diagnostics.CodeAnalysis;
using MeditationCountBot.Dto;
using MeditationCountBot.Services;
using MeditationCountBot.Services.Translate;
using Newtonsoft.Json;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeditationCountBot.Telegram;

public class TelegramMessageHandler : ITelegramMessageHandler
{
    const string START_COMMAND = "/start";
    const string HELP_COMMAND = "/help";
    const string TIMEZONE_COMMAND = "/timezone";
    const string LANGUAGE_COMMAND = "/language";
    const string PREVEOUS_DAY_COMMAND = "/prev";
    
    private readonly ILogger<TelegramMessageHandler> _logger;
    private readonly ICounterService _counterService;
    private readonly IMessagesStore _messagesStore;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILocalizationService _localizationService;

    public TelegramMessageHandler(
        ICounterService counterService,
        ILogger<TelegramMessageHandler> logger,
        IMessagesStore messagesStore,
        IServiceScopeFactory scopeFactory,
        ILocalizationService localizationService)
    {
        _counterService = counterService;
        _logger = logger;
        _messagesStore = messagesStore;
        _scopeFactory = scopeFactory;
        _localizationService = localizationService;
    }

    public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(JsonConvert.SerializeObject(exception));
        return Task.CompletedTask;
    }

    public async Task HandleUpdateAsync(ITelegramBotService telegramBotService, ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        _logger.LogInformation(JsonConvert.SerializeObject(update));
        try
        {
            if (update.Type == UpdateType.Message)
            {
                var message = update.Message;
                var fallbackLanguage = message?.From?.LanguageCode ?? LocalizationService.EN_LANGUAGE;
                var chatId = message?.Chat.Id;
                if (chatId != null)
                {
                    if (message.Chat.Type == ChatType.Private && !string.IsNullOrEmpty(message.Text) &&
                        (message.Text.ToLower() == HELP_COMMAND || message.Text.ToLower() == START_COMMAND))
                    {
                        await telegramBotService.SendStartOrHelpMessageAsync(
                            chatId.Value,
                            "Help",
                            fallbackLanguage,
                            cancellationToken: new CancellationToken());

                        return;
                    }

                    using var scope = _scopeFactory.CreateScope();
                    var serviceProvider = scope.ServiceProvider;
                    var databaseSaveService = serviceProvider.GetRequiredService<IDatabaseSaveService>();

                    var chatModel = await databaseSaveService.GetOrCreateChat(message.Chat);
                    var language = chatModel?.Language ?? fallbackLanguage;
                    if (!string.IsNullOrEmpty(message.Text) &&
                        message.Text.ToLower().Contains(telegramBotService.BotUsername))
                    {
                        var admins = await telegramBotService.GetChatAdministratorsAsync(message.Chat.Id, new CancellationToken());
                        // Only admins can execute this commands
                        if (admins.Any(cm => cm.User.Id == message.From.Id))
                        {
                            if (message.Text.ToLower().Contains(HELP_COMMAND))
                            {
                                var instructionText =
                                    _localizationService.GetTranslateText(language, "InstructionMessage");
                                await telegramBotService.SendInstructionMessageAsync(
                                    chatId.Value,
                                    instructionText,
                                    message.MessageId,
                                    message.MessageThreadId,
                                    cancellationToken: new CancellationToken());
                            } 
                            else if (message.Text.ToLower().Contains(TIMEZONE_COMMAND))
                            {
                                await HandleTimezoneCommand(telegramBotService, message, chatId, language);
                            }
                            else if (message.Text.ToLower().Contains(LANGUAGE_COMMAND))
                            {
                                await HandleLanguageCommand(telegramBotService, message, chatId, language);
                            }
                        }

                        return;
                    }

                    // every user can execute this command
                    if (!string.IsNullOrEmpty(message.Text) && 
                        message.Text.ToLower().Contains(PREVEOUS_DAY_COMMAND))
                    {
                        await HandlePrevCommand(telegramBotService, message, chatId, language);
                        return;
                    }
                    
                    // if (message.NewChatMembers != null && message.NewChatMembers.Any(cm => cm.Username.ToLower() == BotUsername))
                    // {
                    //     await _telegramBotService.SendHelloMessageAsync(
                    //         chatId.Value,
                    //         cancellationToken: cancellationToken,
                    //         message.MessageId);
                    //
                    //     return;
                    // }

                    if (message.From != null && !message.From.IsBot && (!string.IsNullOrEmpty(message.Text) ||
                                                                        !string.IsNullOrEmpty(message.Caption)))
                    {
                        var text = message.Text;
                        if (string.IsNullOrEmpty(message.Text))
                        {
                            text = message.Caption;
                        }

                        var time = TimeParserHelper.ParseTime(text);
                        var totalTime = TimeSpan.Zero;

                        if (time != TimeSpan.Zero)
                        {
                            var counterDto = await _counterService.CountAndSave(
                                chatId.ToString(),
                                time,
                                message.From,
                                message.Date);
                            totalTime = counterDto.Today;
                            
                            await databaseSaveService.SaveSessionRecordAndUpdateChatUser(message, time);
                        }

                        await _messagesStore.Save(chatId.ToString(), new MessageLog
                        {
                            UserId = message.From.Id,
                            MessageId = message.MessageId,
                            MessageDate = message.Date,
                            Text = text,
                            Time = time,
                            TotalTime = totalTime,
                        });
                    }
                }
            }
            else if (update.Type == UpdateType.EditedMessage)
            {
                var editedMessage = update.EditedMessage;
                if (editedMessage != null && editedMessage?.Chat.Id != null)
                {
                    var chatId = editedMessage?.Chat.Id;

                    if (editedMessage.From != null &&
                        (!string.IsNullOrEmpty(editedMessage.Text) || !string.IsNullOrEmpty(editedMessage.Caption)))
                    {
                        var text = editedMessage.Text;
                        if (string.IsNullOrEmpty(editedMessage.Text))
                        {
                            text = editedMessage.Caption;
                        }

                        var loadedMessage = _messagesStore.Load(chatId.ToString(), editedMessage.MessageId);
                        if (loadedMessage != null)
                        {
                            var currentTime = TimeParserHelper.ParseTime(text);
                            var totalTime = TimeSpan.Zero;

                            var diffTime = currentTime - loadedMessage.Time;
                            if (diffTime != TimeSpan.Zero)
                            {
                                var counterDto = await _counterService.ReCountAndSave(
                                    chatId.ToString(),
                                    diffTime,
                                    editedMessage.From);
                                totalTime = counterDto.Today;
                            }

                            await _messagesStore.ReSave(chatId.ToString(), new MessageLog
                            {
                                UserId = editedMessage.From.Id,
                                MessageId = editedMessage.MessageId,
                                MessageDate = editedMessage.Date,
                                Text = text,
                                Time = currentTime,
                                TotalTime = totalTime,
                            });
                        }
                        
                        using var scope = _scopeFactory.CreateScope();
                        var databaseSaveService = scope.ServiceProvider.GetRequiredService<IDatabaseSaveService>();
                        var sessionRecord = await databaseSaveService.GetSessionRecordByMessageId(editedMessage.MessageId);

                        if (sessionRecord != null)
                        {
                            var currentTime = TimeParserHelper.ParseTime(text);

                            var diffTime = currentTime - TimeSpan.FromSeconds(sessionRecord.CountSeconds);
                            if (diffTime != TimeSpan.Zero)
                            {
                                await databaseSaveService.ReSaveSessionRecordAndUpdateChatUser(editedMessage, currentTime, diffTime);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while handling update");
        }
    }

    private async Task HandleLanguageCommand(
        ITelegramBotService telegramBotService,
        Message message,
        [DisallowNull] long? chatId,
        string language)
    {
        var replaceCommand = message.Text.ToLower()
            .Replace("@", string.Empty)
            .Replace(telegramBotService.BotUsername, string.Empty)
            .Replace(LANGUAGE_COMMAND, string.Empty)
            .Trim();

        if (replaceCommand == LocalizationService.RU_LANGUAGE || replaceCommand == LocalizationService.EN_LANGUAGE)
        {
            using var scope = _scopeFactory.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            var databaseSaveService = serviceProvider.GetRequiredService<IDatabaseSaveService>();
            await databaseSaveService.SaveLanguageSettingAsync(chatId, replaceCommand);
            await telegramBotService.SendTextMessageAsync(
                chatId.Value,
                _localizationService.GetTranslateText(replaceCommand, "Settings.SavedSuccess"),
                null,
                false,
                message.MessageThreadId,
                new CancellationToken());
        }
        else
        {
            await telegramBotService.SendTextMessageAsync(
                chatId.Value,
                _localizationService.GetTranslateText(language, "Settings.SupportedLanguage"),
                null,
                false,
                message.MessageThreadId,
                new CancellationToken());
        }
    }

    private async Task HandleTimezoneCommand(
        ITelegramBotService telegramBotService,
        Message message,
        [DisallowNull] long? chatId,
        string language)
    {
        var replaceCommand = message.Text.ToLower()
            .Replace("@", string.Empty)
            .Replace(telegramBotService.BotUsername, string.Empty)
            .Replace(TIMEZONE_COMMAND, string.Empty)
            .Trim();

        if (int.TryParse(replaceCommand, out var timeZoneHour))
        {
            if (timeZoneHour >= -12 && timeZoneHour <= 12)
            {
                using var scope = _scopeFactory.CreateScope();
                var serviceProvider = scope.ServiceProvider;
                var databaseSaveService = serviceProvider.GetRequiredService<IDatabaseSaveService>();
                await databaseSaveService.SaveTimezoneSettingAsync(chatId, timeZoneHour);
                await telegramBotService.SendTextMessageAsync(
                    chatId.Value,
                    _localizationService.GetTranslateText(language, "Settings.SavedSuccess"),
                    null,
                    false,
                    message.MessageThreadId,
                    new CancellationToken());
            }
            else
            {
                await telegramBotService.SendTextMessageAsync(
                    chatId.Value,
                    _localizationService.GetTranslateText(language, "Settings.SupportedTimezone"),
                    null,
                    false,
                    message.MessageThreadId,
                    new CancellationToken());
            }
        }
    }
    
    private async Task HandlePrevCommand(
        ITelegramBotService telegramBotService,
        Message message,
        [DisallowNull] long? chatId,
        string language)
    {
        var replaceCommand = message.Text.ToLower()
            .Replace("@", string.Empty)
            .Replace(telegramBotService.BotUsername, string.Empty)
            .Replace(PREVEOUS_DAY_COMMAND, string.Empty)
            .Trim();

        string sendMessage;
        var previousDayTime = TimeParserHelper.ParseTime(replaceCommand);
        if (previousDayTime != TimeSpan.Zero)
        {
            using var scope = _scopeFactory.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            var databaseSaveService = serviceProvider.GetRequiredService<IDatabaseSaveService>();
            var isSavedPreviousDay = await databaseSaveService.SaveSessionRecordPreviousDay(message, previousDayTime);

            sendMessage = isSavedPreviousDay ? 
                _localizationService.GetTranslateText(language, "Prev.Success") : 
                _localizationService.GetTranslateText(language, "Prev.MoreThan24Hours");;
        }
        else
        {
            sendMessage = _localizationService.GetTranslateText(language, "Prev.NotSetTime");
        }
        
        await telegramBotService.SendTextMessageAsync(
            chatId.Value,
            sendMessage,
            null,
            false,
            message.MessageThreadId,
            new CancellationToken());
    }
}