namespace MeditationCountBot.Services;

public interface ISyncService
{
    Task FillExisting(string logFile);
    Task SyncLogs(string logFile);
}