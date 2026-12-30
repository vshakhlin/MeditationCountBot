using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Data.Repositories;

public interface ISessionRecordRepository : IAsyncRepository<SessionRecordModel>
{
    Task<TimeSpan> TotalTodayMinutesForChat(int chatId, DateTime date);
    Task<List<SessionRecordModel>> ListByUserPeriodReadOnlyAsync(int userId, DateTime dateStart, DateTime dateEnd);
    Task<double> SumRecordsAsync(int chatId, int chatUserUserId);
}