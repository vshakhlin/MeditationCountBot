namespace MeditationCountBot.Services;

public interface IMigrationService
{
    Task Migrate();
    Task<List<string>> MigrateJsonToDatabase();
    Task<List<string>> GetTotalTimes();
    Task<string> UpdateTotalTimes();
}