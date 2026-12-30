namespace MeditationCountBot.Services;

public interface ICalculateResultService
{
    Task<Dictionary<string, string>> CalculateTotalResultsAndSend(bool sendMessage);
    Task UpdateTotalTimes();
}