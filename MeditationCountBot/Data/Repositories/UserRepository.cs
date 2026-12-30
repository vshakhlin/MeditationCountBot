using MeditationCountBot.Data.Context;
using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Data.Repositories;

public class UserRepository(MeditationDbContext dbContext,
    ILogger<BaseRepository<MeditationDbContext, UserModel>> logger)
    : BaseRepository<MeditationDbContext, UserModel>(dbContext, logger), IUserRepository
{
    protected override void CopyEntity(UserModel updatedEntity, UserModel entity)
    {
        updatedEntity.UserId = entity.UserId;
        updatedEntity.AvatarUrl = entity.AvatarUrl;
        updatedEntity.FirstName = entity.FirstName;
        updatedEntity.LastName = entity.LastName;
        updatedEntity.Username = entity.Username;
    }
}