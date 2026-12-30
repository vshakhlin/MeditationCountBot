using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public interface IOldLogReader
{
    List<Update> ReadLogs(string logPath, string logFile);
}