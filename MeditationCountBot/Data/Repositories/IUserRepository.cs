using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Data.Repositories;

public interface IUserRepository : IAsyncRepository<UserModel>;