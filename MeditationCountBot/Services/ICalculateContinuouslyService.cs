using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Services;

public interface ICalculateContinuouslyService
{
    void CalculateContinuouslyDays(List<ChatUserModel> chatParticipants, DateTime dateTimeWithTimeZone, TimeSpan timezone);
}