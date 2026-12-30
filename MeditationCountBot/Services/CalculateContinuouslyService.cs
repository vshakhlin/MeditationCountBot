using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Services;

public class CalculateContinuouslyService(IDateTimeService dateTimeService) : ICalculateContinuouslyService
{
    public void CalculateContinuouslyDays(List<ChatUserModel> chatParticipants, DateTime dateTimeWithTimeZone, TimeSpan timezone)
    {
        foreach (var participant in chatParticipants)
        {
            var lastMeditation = dateTimeService.GetDateTimeWithOffset(participant.LastMeditation, timezone);
            if (lastMeditation.Date == dateTimeWithTimeZone.AddDays(-1).Date)
            {
                participant.ContinuouslyDays += 1;
                participant.BackupContinuouslyDays = participant.ContinuouslyDays;
                participant.BackupLastMeditation = participant.LastMeditation;
            }
            else
            {
                participant.ContinuouslyDays = 0;
            }

            if (participant.ContinuouslyDays > participant.BestContinuouslyDays)
            {
                participant.BestContinuouslyDays = participant.ContinuouslyDays;
            }
        }
    }
}