using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeditationCountBot.Telegram;

public class TelegramBotService : ITelegramBotService
{
    private ITelegramBotClient _botClient;
    private string _username;
    private readonly ILogger<TelegramMessageHandler> _logger;
    private readonly ITelegramMessageHandler _telegramMessageHandler;

    public TelegramBotService(
        ILogger<TelegramMessageHandler> logger,
        ITelegramMessageHandler telegramMessageHandler)
    {
        _logger = logger;
        _telegramMessageHandler = telegramMessageHandler;
    }

    public void Initialize(string key, string username)
    {
        _logger.LogInformation("Initialize bot");
        var botClient = new TelegramBotClient(key, 
            new HttpClient()
            {
                Timeout = TimeSpan.FromMinutes(3),
            });

        _username = username;
        _botClient = botClient;
        SubscribeUpdates(botClient, new CancellationToken());
    }

    private void SubscribeUpdates(
        TelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = new[] { UpdateType.Message, UpdateType.EditedMessage },
        };

        botClient.StartReceiving(async (client, update, arg3) =>
            {
                await _telegramMessageHandler.HandleUpdateAsync(this, client, update, arg3);
            },
            _telegramMessageHandler.HandleErrorAsync,
            receiverOptions,
            cancellationToken
        );
    }
   
    public string BotUsername => _username;

    public async Task<Message> SendInstructionMessageAsync(
        long chatIdLong,
        string text,
        int? messageId,
        int? messageThreadId = null,
        CancellationToken cancellationToken = default)
    {
        var botClient = GetBotClient();

        return await botClient.SendTextMessageAsync(
            chatId: chatIdLong,
            replyToMessageId: messageId, 
            text: text,
            parseMode: ParseMode.MarkdownV2,
            messageThreadId: messageThreadId,
            cancellationToken: cancellationToken);
    }
    
    public async Task<ChatMember[]> GetChatAdministratorsAsync(
        long chatIdLong,
        CancellationToken cancellationToken)
    {
        var botClient = GetBotClient();

        return await botClient.GetChatAdministratorsAsync(
            chatId: chatIdLong,
            cancellationToken: cancellationToken);
    }
    
    public async Task<Message> SendStartOrHelpMessageAsync(
        long chatIdLong,
        string textKey,
        string language,
        CancellationToken cancellationToken)
    {
        var botClient = GetBotClient();

        return await botClient.SendTextMessageAsync(
            chatId: chatIdLong,
            text: "Привет, этот бот создан для подсчета медитаций в группах, по вопросам и предложениям пишите в личку @vshakhlin",
            parseMode: ParseMode.MarkdownV2,
            disableNotification: true,
            cancellationToken: cancellationToken);
    }

    public async Task<Message> SendTextMessageAsync(
        long chatIdLong,
        string text,
        string messageId,
        bool isComplain,
        int? messageThreadId = null,
        CancellationToken cancellationToken = default)
    {
        var botClient = GetBotClient();
        
        return await botClient.SendTextMessageAsync(
            chatId: chatIdLong,
            text: text,
            parseMode: ParseMode.MarkdownV2,
            messageThreadId: messageThreadId, 
            disableNotification: true,
            // replyToMessageId: update.Message.MessageId,
            // replyMarkup: isComplain ? new InlineKeyboardMarkup(
            //     InlineKeyboardButton.WithCallbackData(
            //         _localizationService.GetTranslation("Complain", language),
            //         messageId)) : default,
            cancellationToken: cancellationToken);
    }

    private ITelegramBotClient GetBotClient()
    {
        return _botClient;
    }
}