using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public interface ILogReader
{
    List<Message> ReadLogs(string logPath, string logFile);
}