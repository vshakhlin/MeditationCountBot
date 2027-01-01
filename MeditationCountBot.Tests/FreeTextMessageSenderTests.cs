using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Dto;
using MeditationCountBot.Services;
using MeditationCountBot.Telegram;
using Moq;

namespace MeditationCountBot.Tests;

public class FreeTextMessageSenderTests
{
    [Fact]
    public async Task SendMessageToAllGroupsInTestModeShouldSendOnlyToTestChat()
    {
        var chatRepository = new Mock<IChatRepository>();
        chatRepository
            .Setup(_ => _.ListAllAsync())
            .ReturnsAsync(
            [
                new ChatModel { Id = 1, ChatId = -1002065988567, Language = "ru" },
                new ChatModel { Id = 2, ChatId = -455396485, Language = "ru" },
            ]);
        var messageSender = new Mock<ITelegramMessageSender>();
        messageSender
            .Setup(_ => _.SendMessage(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SendingResult { IsSuccess = true });

        var sender = new FreeTextMessageSender(messageSender.Object, chatRepository.Object);

        var result = await sender.SendMessageToAllGroups("hello", "test", CancellationToken.None);

        Assert.Equal(["-455396485"], result);
        messageSender.Verify(
            _ => _.SendMessage("-455396485", "hello", null, null, It.IsAny<CancellationToken>()),
            Times.Once);
        messageSender.Verify(
            _ => _.SendMessage("-1002065988567", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SendMessageToAllGroupsShouldSendToEveryChatFromDatabase()
    {
        var chatRepository = new Mock<IChatRepository>();
        chatRepository
            .Setup(_ => _.ListAllAsync())
            .ReturnsAsync(
            [
                new ChatModel { Id = 1, ChatId = -1002065988567, Language = "ru" },
                new ChatModel { Id = 2, ChatId = -455396485, Language = "ru" },
            ]);
        var messageSender = new Mock<ITelegramMessageSender>();
        messageSender
            .Setup(_ => _.SendMessage(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SendingResult { IsSuccess = true });

        var sender = new FreeTextMessageSender(messageSender.Object, chatRepository.Object);

        var result = await sender.SendMessageToAllGroups("hello", "prod", CancellationToken.None);

        Assert.Equal(["-1002065988567", "-455396485"], result);
        messageSender.Verify(
            _ => _.SendMessage(It.IsAny<string>(), "hello", null, null, It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task SendMessageToAllGroupsShouldIgnoreEmptyMessage()
    {
        var chatRepository = new Mock<IChatRepository>();
        var messageSender = new Mock<ITelegramMessageSender>();
        var sender = new FreeTextMessageSender(messageSender.Object, chatRepository.Object);

        var result = await sender.SendMessageToAllGroups("", "prod", CancellationToken.None);

        Assert.Empty(result);
        chatRepository.Verify(_ => _.ListAllAsync(), Times.Never);
        messageSender.Verify(
            _ => _.SendMessage(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
