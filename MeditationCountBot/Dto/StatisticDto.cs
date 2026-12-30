namespace MeditationCountBot.Dto;

public class StatisticDto
{
    public double TotalPeriodSeconds { get; set; }
    public double PeriodSecondsAverage { get; set; }
    public List<SessionRecordDto> Records { get; set; }
}