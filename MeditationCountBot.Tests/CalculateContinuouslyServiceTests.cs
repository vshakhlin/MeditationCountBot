using MeditationCountBot.Data.Models;
using MeditationCountBot.Dto;
using MeditationCountBot.Services;

namespace MeditationCountBot.Tests;

public class CalculateContinuouslyServiceTests
{
    [Fact]
    public void CalculateContinuouslyShouldResetContinuouslyDaysTest()
    {
        var chatUsers = new List<ChatUserModel>()
        {
            new ChatUserModel()
            {
                Id = 1,
                TotalTime = TimeSpan.FromMinutes(60),
                ContinuouslyDays = 1,
                LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
                BackupContinuouslyDays = 1,
                BackupLastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
            },
            new ChatUserModel()
            {
                Id = 2,
                TotalTime = TimeSpan.FromMinutes(180),
                ContinuouslyDays = 0,
                LastMeditation = DateTime.Parse("2024-07-24T09:38:57Z"),
                BackupContinuouslyDays = 1,
                BackupLastMeditation = DateTime.Parse("2024-07-23T09:38:57Z")
            }
        };
        
        
        var calculateContinuouslyService = new CalculateContinuouslyService(new DateTimeService());
        calculateContinuouslyService.CalculateContinuouslyDays(chatUsers, DateTime.UtcNow, TimeSpan.FromHours(3));
        
        Assert.Equal(0, chatUsers[0].ContinuouslyDays);
        Assert.Equal(1, chatUsers[0].BackupContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-23T18:20:52Z"), chatUsers[0].BackupLastMeditation);
        Assert.Equal(0, chatUsers[1].ContinuouslyDays);
        Assert.Equal(1, chatUsers[1].BackupContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-23T09:38:57Z"), chatUsers[1].BackupLastMeditation);
    }
    
    [Fact]
    public void CalculateContinuouslyShouldAddContinuouslyDaysTest()
    {
        var chatUsers = new List<ChatUserModel>()
        {
            new ChatUserModel()
            {
                Id = 1,
                TotalTime = TimeSpan.FromMinutes(60),
                ContinuouslyDays = 1,
                LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
                BackupContinuouslyDays = 1,
                BackupLastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
            },
            new ChatUserModel()
            {
                Id = 2,
                TotalTime = TimeSpan.FromMinutes(180),
                ContinuouslyDays = 1,
                LastMeditation = DateTime.Parse("2024-07-24T20:58:52Z"),
                BackupContinuouslyDays = 0,
                BackupLastMeditation = DateTime.Parse("2024-07-24T09:38:57Z")
            }
        };
        
        var calculateContinuouslyService = new CalculateContinuouslyService(new DateTimeService());
        calculateContinuouslyService.CalculateContinuouslyDays(chatUsers, DateTime.Parse("2024-07-25T00:00:52Z"), TimeSpan.FromHours(3));
        
        Assert.Equal(0, chatUsers[0].ContinuouslyDays);
        Assert.Equal(1, chatUsers[0].BackupContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-23T18:20:52Z"), chatUsers[0].BackupLastMeditation);
        Assert.Equal(2, chatUsers[1].ContinuouslyDays);
        Assert.Equal(2, chatUsers[1].BackupContinuouslyDays);
        Assert.Equal(2, chatUsers[1].BestContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-24T20:58:52Z"), chatUsers[1].BackupLastMeditation);
    }
}