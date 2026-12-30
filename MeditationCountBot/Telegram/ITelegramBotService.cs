using Telegram.Bot.Types;

namespace MeditationCountBot.Telegram;

public interface ITelegramBotService
{
    void Initialize(string key, string username);

    Task<ChatMember[]> GetChatAdministratorsAsync(
        long chatIdLong,
        CancellationToken cancellationToken);

    Task<Message> SendInstructionMessageAsync(
        long chatIdLong,
        string text,
        int? messageId,
        int? messageThreadId = null,
        CancellationToken cancellationToken = default);

    Task<Message> SendStartOrHelpMessageAsync(
        long chatIdLong,
        string textKey,
        string language,
        CancellationToken cancellationToken);

    Task<Message> SendTextMessageAsync(
        long chatIdLong,
        string text,
        string messageId,
        bool isComplain,
        int? messageThreadId = null,
        CancellationToken cancellationToken = default);

    string BotUsername { get; }
}