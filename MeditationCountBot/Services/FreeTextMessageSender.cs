using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Telegram;

namespace MeditationCountBot.Services;

public class FreeTextMessageSender(ITelegramMessageSender messageSender, IChatRepository chatRepository) : IFreeTextMessageSender
{
    public async Task<List<string>> SendMessageToAllGroups(string message, string mode, CancellationToken cancellationToken)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(message))
        {
            return result;
        }

        var markdownMessage = MarkdownHelper.Escape(message);
        var chats = await chatRepository.ListAllAsync();
        foreach (var chat in chats)
        {
            if (mode == "test" && chat.ChatId != -455396485)
            {
                continue;
            }

            var chatId = chat.ChatId.ToString();
            await messageSender.SendMessage(chatId, markdownMessage, null, null, cancellationToken);
            result.Add(chatId);
        }

        return result;
    }
}
