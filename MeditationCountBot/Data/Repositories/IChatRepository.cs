using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Data.Repositories;

public interface IChatRepository : IAsyncRepository<ChatModel>
{
    Task<IList<ChatModel>> ListAllWithUsersAsync();
}