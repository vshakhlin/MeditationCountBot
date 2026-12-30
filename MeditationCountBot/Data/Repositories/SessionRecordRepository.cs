using MeditationCountBot.Data.Context;
using MeditationCountBot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MeditationCountBot.Data.Repositories;

public class SessionRecordRepository(
    MeditationDbContext dbContext,
    ILogger<BaseRepository<MeditationDbContext, SessionRecordModel>> logger)
    : BaseRepository<MeditationDbContext, SessionRecordModel>(dbContext, logger), ISessionRecordRepository
{
    public async Task<TimeSpan> TotalTodayMinutesForChat(int chatId, DateTime date)
    {
        // calculate sum of session seconds use range between two date
        // for example date - time now in UTC 20.10.2025 21:01 (that in Moscow time is 21.10.2025 00:01)
        // so we calculate all session between 19.10.2025 21:01 and 20.10.2025 21:01
        var sumSeconds = await DbContext.SessionRecords
            .Where(sr => sr.ChatId == chatId && sr.RecordedAt > date.AddHours(-24) && sr.RecordedAt < date)
            .SumAsync(sr => sr.CountSeconds);
        return TimeSpan.FromSeconds(sumSeconds);
    }

    public async Task<List<SessionRecordModel>> ListByUserPeriodReadOnlyAsync(int userId, DateTime dateStart, DateTime dateEnd)
    {
        return await DbContext.SessionRecords
            .AsNoTracking()
            .Where(sr => sr.UserId == userId && sr.RecordedAt > dateStart && sr.RecordedAt < dateEnd)
            .OrderByDescending(sr => sr.RecordedAt)
            .ToListAsync();
    }

    public async Task<double> SumRecordsAsync(int chatId, int userId)
    {
        return await DbContext.SessionRecords
            .AsNoTracking()
            .Where(sr => sr.UserId == userId && sr.ChatId == chatId)
            .SumAsync(sr => sr.CountSeconds);
    }

    protected override void CopyEntity(SessionRecordModel updatedEntity, SessionRecordModel entity)
    {
        updatedEntity.ChatId = entity.ChatId;
        updatedEntity.MessageId = entity.MessageId;
        updatedEntity.UserId = entity.UserId;
        updatedEntity.CountSeconds = entity.CountSeconds;
        // RecordedAt not update because we need save original RecordedAt
    }
}