using MeditationCountBot.Dto;

namespace MeditationCountBot.Services.Statistic;

public interface IStatisticService
{
    Task<StatisticDto?> UserStatistic(long userId, DateTime periodStart, DateTime periodEnd);
}