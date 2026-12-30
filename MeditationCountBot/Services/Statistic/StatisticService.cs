using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Dto;

namespace MeditationCountBot.Services.Statistic;

public class StatisticService(
    IDateTimeService dateTimeService,
    IUserRepository userRepository,
    IChatUserRepository chatUserRepository,
    ISessionRecordRepository sessionRecordRepository) : IStatisticService
{
    public async Task<StatisticDto?> UserStatistic(long userId, DateTime periodStart, DateTime periodEnd)
    {
        StatisticDto? statisticDto = null;
        var user = await userRepository.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null)
        {
            // var (start, end) = GetPeriod(periodType);
            var sessionRecords = await sessionRecordRepository.ListByUserPeriodReadOnlyAsync(user.Id, periodStart, periodEnd);
            var clearSessionRecords = ClearDuplicates(sessionRecords);

            return BuildStatistic(clearSessionRecords);
        }

        return statisticDto;
    }

    private StatisticDto BuildStatistic(List<SessionRecordModel> sessionRecords)
    {
        var statistic = new StatisticDto()
        {
            TotalPeriodSeconds = 0,
            Records = new List<SessionRecordDto>()
        };
        if (sessionRecords.Count == 0)
        {
            return statistic;
        }


        var lastDate = sessionRecords.First().RecordedAt.Date;
        var currentRecord = new SessionRecordDto()
        {
            CountSeconds = 0,
            RecordedDate = lastDate,
        };
        foreach (var sessionRecord in sessionRecords)
        {
            if (lastDate != sessionRecord.RecordedAt.Date)
            {
                statistic.Records.Add(currentRecord);
                currentRecord = new SessionRecordDto()
                {
                    CountSeconds = sessionRecord.CountSeconds,
                    RecordedDate = lastDate,
                };
            }
            else
            {
                currentRecord.CountSeconds += sessionRecord.CountSeconds;
            }

            statistic.TotalPeriodSeconds += sessionRecord.CountSeconds;

            lastDate = sessionRecord.RecordedAt.Date;
        }
        statistic.Records.Add(currentRecord);

        statistic.PeriodSecondsAverage = statistic.TotalPeriodSeconds / sessionRecords.Count;

        return statistic;
    }

    private List<SessionRecordModel> ClearDuplicates(List<SessionRecordModel> sessionRecords)
    {
        if (sessionRecords.Count == 0)
        {
            return sessionRecords;
        }

        DateTime lastDate = sessionRecords.First().RecordedAt.Date;
        int lastChatId = sessionRecords.First().ChatId;
        double lastCountSeconds = sessionRecords.First().CountSeconds;
        var result = new List<SessionRecordModel>();
        foreach (var sessionRecord in sessionRecords)
        {
            bool isNotDuplicate = !(lastDate.Date == sessionRecord.RecordedAt.Date
                                    && lastCountSeconds == sessionRecord.CountSeconds
                                    && lastChatId != sessionRecord.ChatId);

            lastDate = sessionRecord.RecordedAt.Date;
            lastChatId = sessionRecord.ChatId;
            lastCountSeconds = sessionRecord.CountSeconds;
            if (isNotDuplicate)
            {
                result.Add(sessionRecord);
            }
        }

        return result;
    }

    private (DateTime start, DateTime end) GetPeriod(PeriodType periodType)
    {
        switch (periodType)
        {
            case PeriodType.Week:
                return GetWeekPeriod();
            case PeriodType.Month:
                return GetMonthPeriod();
            case PeriodType.Year:
                return GetYearPeriod();
        }

        throw new NotImplementedException($"Period type {periodType} not implemented");
    }

    private (DateTime startDay, DateTime endDay) DayPeriod()
    {
        // TODO: replace to date with timezone
        var now = dateTimeService.GetDateTimeUtcNow();
        var startDay = dateTimeService.StartDayTime(now);
        var endDay = dateTimeService.EndDayTime(now);
        return (startDay, endDay);
    }

    private (DateTime start, DateTime end) GetWeekPeriod()
    {
        var (startDay, endDay) = DayPeriod();
        var startPeriod = dateTimeService.FirstDayOfWeek(startDay);
        var endPeriod = dateTimeService.LastDayOfWeek(endDay);
        return (startPeriod, endPeriod);
    }

    private (DateTime start, DateTime end) GetMonthPeriod()
    {
        var (startDay, endDay) = DayPeriod();
        var startPeriod = dateTimeService.FirstDayOfMonth(startDay);
        var endPeriod = dateTimeService.LastDayOfMonth(endDay);
        return (startPeriod, endPeriod);
    }

    private (DateTime start, DateTime end) GetYearPeriod()
    {
        var (startDay, endDay) = DayPeriod();
        var startPeriod = dateTimeService.FirstDayOfYear(startDay);
        var endPeriod = dateTimeService.LastDayOfYear(endDay);
        return (startPeriod, endPeriod);
    }
}