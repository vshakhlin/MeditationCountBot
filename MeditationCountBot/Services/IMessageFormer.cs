using MeditationCountBot.Data.Models;
using MeditationCountBot.Dto;

namespace MeditationCountBot.Services;

public interface IMessageFormer
{
    string CreateMessage(ChatModel chat, TimeSpan totalTodayTime);
}