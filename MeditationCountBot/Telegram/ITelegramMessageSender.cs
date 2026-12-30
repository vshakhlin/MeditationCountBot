using MeditationCountBot.Dto;

namespace MeditationCountBot.Telegram;

public interface ITelegramMessageSender
{
    Task<SendingResult> SendMessage(
        string chatId,
        string text,
        string messageId,
        int? messageThreadId = null,
        CancellationToken cancellationToken = default);
}