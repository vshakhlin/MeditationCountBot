using MeditationCountBot.Data.Context;
using MeditationCountBot.Data.Models;

namespace MeditationCountBot.Data.Repositories;

public class ChatUserRepository(MeditationDbContext dbContext,
    ILogger<BaseRepository<MeditationDbContext, ChatUserModel>> logger)
    : BaseRepository<MeditationDbContext, ChatUserModel>(dbContext, logger), IChatUserRepository
{
    protected override void CopyEntity(ChatUserModel updatedEntity, ChatUserModel entity)
    {
        updatedEntity.ChatId = entity.ChatId;
        updatedEntity.UserId = entity.UserId;
        updatedEntity.TotalTime = entity.TotalTime;
        updatedEntity.BestContinuouslyDays = entity.BestContinuouslyDays;
        updatedEntity.ContinuouslyDays = entity.ContinuouslyDays;
        updatedEntity.BackupContinuouslyDays = entity.BackupContinuouslyDays;
        updatedEntity.LastMeditation = entity.LastMeditation;
        updatedEntity.BackupLastMeditation = entity.BackupLastMeditation;
    }
}