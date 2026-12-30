using MeditationCountBot.Data.Context;
using MeditationCountBot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MeditationCountBot.Data.Repositories;

public class ChatRepository(MeditationDbContext dbContext,
    ILogger<BaseRepository<MeditationDbContext, ChatModel>> logger)
    : BaseRepository<MeditationDbContext, ChatModel>(dbContext, logger), IChatRepository
{
    public async Task<IList<ChatModel>> ListAllWithUsersAsync()
    {
        return await DbContext.Set<ChatModel>()
            .Include(c => c.Users)
            .ThenInclude(cu => cu.User)
            .ToListAsync();
    }

    protected override void CopyEntity(ChatModel updatedEntity, ChatModel entity)
    {
        updatedEntity.ChatId = entity.ChatId;
        updatedEntity.Title = entity.Title;
        updatedEntity.YesterdayTime = entity.YesterdayTime;
        updatedEntity.TotalTime = entity.TotalTime;
        updatedEntity.BestTime = entity.BestTime;
        updatedEntity.TimeZone = entity.TimeZone;
        updatedEntity.Language = entity.Language;
    }
}