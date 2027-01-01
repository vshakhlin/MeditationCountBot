using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeditationCountBot.Tests;

public class ReCalculateResultServiceTests
{
    [Fact]
    public async Task ReCalculateShouldRestoreStreakFromDatabaseBackupAndLogs()
    {
        var chatUser = new ChatUserModel
        {
            Id = 1,
            ChatId = 1,
            UserId = 10,
            ContinuouslyDays = 0,
            BackupContinuouslyDays = 2,
            BestContinuouslyDays = 4,
            LastMeditation = DateTime.Parse("2024-07-20T10:00:00Z"),
            BackupLastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
            User = new UserModel { Id = 10, UserId = 453949424 },
        };
        var chat = new ChatModel
        {
            Id = 1,
            ChatId = -1002065988567,
            Language = "ru",
            Users = [chatUser],
        };

        var chatRepository = new Mock<IChatRepository>();
        chatRepository.Setup(_ => _.ListAllWithUsersAsync()).ReturnsAsync([chat]);
        chatRepository.Setup(_ => _.SaveAsync()).Returns(Task.CompletedTask);

        var logReader = new Mock<ILogReader>();
        logReader
            .Setup(_ => _.ReadLogs(LogReader.LogsPath, "log.txt"))
            .Returns(
            [
                new Message
                {
                    MessageId = 1,
                    Text = "+20",
                    Date = DateTime.Parse("2024-07-24T09:38:57Z"),
                    From = new User { Id = 453949424, FirstName = "beibit" },
                    Chat = new Chat { Id = -1002065988567, Type = ChatType.Supergroup },
                },
            ]);

        var dateTimeService = new Mock<IDateTimeService>();
        dateTimeService.Setup(_ => _.GetDateTimeUtcNow()).Returns(DateTime.Parse("2024-07-25T00:00:00Z"));

        var service = new ReCalculateResultService(
            chatRepository.Object,
            dateTimeService.Object,
            logReader.Object,
            Mock.Of<ILogger<ReCalculateResultService>>());

        var result = await service.ReCalculate("log.txt", DateTime.Parse("2024-07-24T23:00:00Z"));

        Assert.Equal(["-1002065988567"], result);
        Assert.Equal(3, chatUser.ContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-24T09:38:57Z"), chatUser.LastMeditation);
        chatRepository.Verify(_ => _.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task ReCalculateShouldSkipUserWhenStreakAlreadyMatchesBackup()
    {
        var chatUser = new ChatUserModel
        {
            Id = 1,
            ChatId = 1,
            UserId = 10,
            ContinuouslyDays = 3,
            BackupContinuouslyDays = 2,
            LastMeditation = DateTime.Parse("2024-07-24T09:38:57Z"),
            BackupLastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
            User = new UserModel { Id = 10, UserId = 453949424 },
        };
        var chat = new ChatModel
        {
            Id = 1,
            ChatId = -1002065988567,
            Language = "ru",
            Users = [chatUser],
        };

        var chatRepository = new Mock<IChatRepository>();
        chatRepository.Setup(_ => _.ListAllWithUsersAsync()).ReturnsAsync([chat]);

        var logReader = new Mock<ILogReader>();
        logReader
            .Setup(_ => _.ReadLogs(It.IsAny<string>(), It.IsAny<string>()))
            .Returns([]);

        var dateTimeService = new Mock<IDateTimeService>();
        dateTimeService.Setup(_ => _.GetDateTimeUtcNow()).Returns(DateTime.UtcNow);

        var service = new ReCalculateResultService(
            chatRepository.Object,
            dateTimeService.Object,
            logReader.Object,
            Mock.Of<ILogger<ReCalculateResultService>>());

        await service.ReCalculate("log.txt", DateTime.Parse("2024-07-24T23:00:00Z"));

        Assert.Equal(3, chatUser.ContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-24T09:38:57Z"), chatUser.LastMeditation);
        chatRepository.Verify(_ => _.SaveAsync(), Times.Never);
    }
}
