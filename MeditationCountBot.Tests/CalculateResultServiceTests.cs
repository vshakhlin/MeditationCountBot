using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Dto;
using MeditationCountBot.Services;
using MeditationCountBot.Services.Translate;
using MeditationCountBot.Telegram;
using Microsoft.Extensions.Logging;
using Moq;

namespace MeditationCountBot.Tests;

public class CalculateResultServiceTests
{
    private List<ChatModel> GetMockChats(string lang)
    {
        return
        [
            new ChatModel()
            {
                Id = 1,
                ChatId = -1002065988567,
                BestTime = TimeSpan.FromMinutes(480),
                YesterdayTime = TimeSpan.FromMinutes(320),
                TimeZone = TimeSpan.FromHours(3),
                Language = lang,
                Users = new List<ChatUserModel>()
                {
                    new ChatUserModel()
                    {
                        Id = 1,
                        ChatId = 1,
                        User = new UserModel()
                        {
                            Id = 1,
                            UserId = 453949424,
                            LastName = "akbayev",
                            FirstName = "beibit",
                            Username = null,
                        },
                        TotalTime = TimeSpan.FromMinutes(60),
                        ContinuouslyDays = 1,
                        LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z")
                    },
                    new ChatUserModel()
                    {
                        Id = 2,
                        ChatId = 1,
                        User = new UserModel()
                        {
                            UserId = 1083580632,
                            LastName = "Po",
                            FirstName = "Anna",
                            Username = "AnnaPot23",
                        },
                        TotalTime = TimeSpan.FromMinutes(180),
                        ContinuouslyDays = 2,
                        LastMeditation = DateTime.Parse("2024-07-24T09:38:57Z")
                    },
                    new ChatUserModel()
                    {
                        Id = 3,
                        ChatId = 1,
                        User = new UserModel()
                        {
                            UserId = 832931269,
                            LastName = "Kovalenko",
                            FirstName = "Marina",
                            Username = "marina_yogina",
                        },
                        TotalTime = TimeSpan.Parse("9.22:57:00"), // 12,960 + 1320 + 57   
                        ContinuouslyDays = 2,
                        LastMeditation = DateTime.Parse("2024-07-24T20:38:57Z")
                    }
                }
            },

            new ChatModel()
            {
                Id = 2,
                ChatId = -455396485,
                BestTime = TimeSpan.FromMinutes(100),
                YesterdayTime = TimeSpan.FromMinutes(100),
                TimeZone = TimeSpan.FromHours(5),
                Language = lang,
                Users = new List<ChatUserModel>()
            },

            new ChatModel()
            {
                Id = 3,
                ChatId = -1002065988568,
                BestTime = TimeSpan.FromMinutes(100),
                YesterdayTime = TimeSpan.FromMinutes(100),
                TimeZone = TimeSpan.FromHours(8),
                Language = lang,
                Users = new List<ChatUserModel>()
                {
                    new ChatUserModel()
                    {
                        Id = 4,
                        ChatId = 3,
                        User = new UserModel()
                        {
                            Id = 4,
                            UserId = 453949424,
                            LastName = "akbayev",
                            FirstName = "beibit",
                            Username = null,
                        },
                        TotalTime = TimeSpan.FromMinutes(60),
                        ContinuouslyDays = 1,
                        LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z")
                    },
                }
            },

            new ChatModel()
            {
                Id = 4,
                ChatId = -1002065988569,
                BestTime = TimeSpan.FromMinutes(100),
                YesterdayTime = TimeSpan.FromMinutes(100),
                TimeZone = TimeSpan.FromHours(-5),
                Language = lang,
                Users = new List<ChatUserModel>()
                {
                    new ChatUserModel()
                    {
                        Id = 5,
                        ChatId = 4,
                        User = new UserModel()
                        {
                            Id = 5,
                            UserId = 453949424,
                            LastName = "akbayev",
                            FirstName = "beibit",
                            Username = null,
                        },
                        TotalTime = TimeSpan.FromMinutes(60),
                        ContinuouslyDays = 1,
                        LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z")
                    },
                }
            }
        ];
    }

    [Fact]
    public async Task CalculateAndSendBaseTest()
    {
        var mockPraiseAndCheerMessage = new Mock<IPraiseAndCheerMessage>();
        mockPraiseAndCheerMessage.Setup(_ => _.GetRandomCheerMessage(It.IsAny<string>())).Returns("Не сдавайтесь\\! 🙏");

        var localization = new LocalizationService();
        var messageFormatter = new MessageFormer(new TimeFormatter(localization), mockPraiseAndCheerMessage.Object, localization);
        var mockTelegramMessageSender = new Mock<ITelegramMessageSender>();
        mockTelegramMessageSender.Setup(_ => _.SendMessage(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SendingResult()
            {
                IsSuccess = true,
            });
        var dateTimeService = new Mock<IDateTimeService>();
        dateTimeService.Setup(_ => _.GetDateTimeUtcNow())
            .Returns(DateTime.Parse("2024-07-24T21:00:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(3))))
            .Returns(DateTime.Parse("2024-07-25T00:01:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(5))))
            .Returns(DateTime.Parse("2024-07-25T02:01:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(8))))
            .Returns(DateTime.Parse("2024-07-25T05:00:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(-5))))
            .Returns(DateTime.Parse("2024-07-24T16:01:57Z"));

        var databaseCachedService = new Mock<IDatabaseCachedService>();
        databaseCachedService.Setup(_ => _.TryGetChatId(It.Is<long>(c => c == -1002065988567))).Returns(1);
        databaseCachedService.Setup(_ => _.TryGetChatId(It.Is<int>(c => c == -455396485))).Returns(2);
        
        var sessionRecordsRepository = new Mock<ISessionRecordRepository>();
        sessionRecordsRepository
            .Setup(_ => _.TotalTodayMinutesForChat(It.Is<int>(c => c == 1), It.IsAny<DateTime>()))
            .ReturnsAsync(TimeSpan.FromMinutes(123));
        sessionRecordsRepository
            .Setup(_ => _.TotalTodayMinutesForChat(It.Is<int>(c => c == 2), It.IsAny<DateTime>()))
            .ReturnsAsync(TimeSpan.Zero);

        var chats = GetMockChats(LocalizationService.RU_LANGUAGE);
        var chatRepository = new Mock<IChatRepository>();
        chatRepository
            .Setup(_ => _.ListAllWithUsersAsync())
            .ReturnsAsync(chats);

        var calculateResultService = new CalculateResultService(
            messageFormatter,
            mockTelegramMessageSender.Object,
            new CalculateContinuouslyService(new DateTimeService()),
            dateTimeService.Object,
            Mock.Of<ILogger<CalculateResultService>>(),
            sessionRecordsRepository.Object,
            databaseCachedService.Object,
            chatRepository.Object,
            Mock.Of<IChatUserRepository>());

        var result = await calculateResultService.CalculateTotalResultsAndSend(true);

        chatRepository.Verify(
            _ => _.SaveAsync(),
            Times.Once);
        
        var expectedMessage = "Общее время медитации 123 \\(2 часа 3 минуты\\)\nНа 197 меньше чем вчера\\. Не сдавайтесь\\! 🙏\n\nМедитируют 3 дня подряд:\n \\- Anna Po \\(@AnnaPot23\\) Всего: 180 минут\n \\- Marina Kovalenko \\(@marina\\_yogina\\) Всего: 14337 минут";
        mockTelegramMessageSender.Verify(
            _ => _.SendMessage(
                It.Is<string>(chatId => chatId == "-1002065988567"),
                It.Is<string>(message => message == expectedMessage),
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        
        Assert.Single(result);
    }
    
    [Fact]
    public async Task CalculateAndSendEnBaseTest()
    {
        var mockPraiseAndCheerMessage = new Mock<IPraiseAndCheerMessage>();
        mockPraiseAndCheerMessage.Setup(_ => _.GetRandomCheerMessage(It.IsAny<string>())).Returns("Don't give up\\! 🙏");

        var localization = new LocalizationService();
        var messageFormatter = new MessageFormer(new TimeFormatter(localization), mockPraiseAndCheerMessage.Object, localization);
        var mockTelegramMessageSender = new Mock<ITelegramMessageSender>();
        mockTelegramMessageSender.Setup(_ => _.SendMessage(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SendingResult()
            {
                IsSuccess = true,
            });
        var dateTimeService = new Mock<IDateTimeService>();
        dateTimeService.Setup(_ => _.GetDateTimeUtcNow())
            .Returns(DateTime.Parse("2024-07-24T21:00:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(3))))
            .Returns(DateTime.Parse("2024-07-25T00:01:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(5))))
            .Returns(DateTime.Parse("2024-07-25T02:01:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(8))))
            .Returns(DateTime.Parse("2024-07-25T05:00:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(-5))))
            .Returns(DateTime.Parse("2024-07-24T16:01:57Z"));

        var databaseCachedService = new Mock<IDatabaseCachedService>();
        databaseCachedService.Setup(_ => _.TryGetChatId(It.Is<long>(c => c == -1002065988567))).Returns(1);
        databaseCachedService.Setup(_ => _.TryGetChatId(It.Is<int>(c => c == -455396485))).Returns(2);
        
        var sessionRecordsRepository = new Mock<ISessionRecordRepository>();
        sessionRecordsRepository
            .Setup(_ => _.TotalTodayMinutesForChat(It.Is<int>(c => c == 1), It.IsAny<DateTime>()))
            .ReturnsAsync(TimeSpan.FromMinutes(123));
        sessionRecordsRepository
            .Setup(_ => _.TotalTodayMinutesForChat(It.Is<int>(c => c == 2), It.IsAny<DateTime>()))
            .ReturnsAsync(TimeSpan.Zero);

        var chats = GetMockChats(LocalizationService.EN_LANGUAGE);
        var chatRepository = new Mock<IChatRepository>();
        chatRepository
            .Setup(_ => _.ListAllWithUsersAsync())
            .ReturnsAsync(chats);

        var calculateResultService = new CalculateResultService(
            messageFormatter,
            mockTelegramMessageSender.Object,
            new CalculateContinuouslyService(new DateTimeService()),
            dateTimeService.Object,
            Mock.Of<ILogger<CalculateResultService>>(),
            sessionRecordsRepository.Object,
            databaseCachedService.Object,
            chatRepository.Object,
            Mock.Of<IChatUserRepository>());

        var result = await calculateResultService.CalculateTotalResultsAndSend(true);

        chatRepository.Verify(
            _ => _.SaveAsync(),
            Times.Once);
        
        var expectedMessage = "Total meditation time is 123 \\(2 hours 3 minutes\\)\n197 minutes less than yesterday\\. Don't give up\\! 🙏\n\nMeditate for 3 days in a row:\n \\- Anna Po \\(@AnnaPot23\\) Total: 180 minutes\n \\- Marina Kovalenko \\(@marina\\_yogina\\) Total: 14337 minutes";
        mockTelegramMessageSender.Verify(
            _ => _.SendMessage(
                It.Is<string>(chatId => chatId == "-1002065988567"),
                It.Is<string>(message => message == expectedMessage),
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        
        Assert.Single(result);
    }
    
    [Fact]
    public async Task CalculateAndSendHabitTest()
    {
        var mockPraiseAndCheerMessage = new Mock<IPraiseAndCheerMessage>();
        mockPraiseAndCheerMessage.Setup(_ => _.GetRandomCheerMessage(It.IsAny<string>())).Returns("Не сдавайтесь\\! 🙏");

        var localization = new LocalizationService();
        var messageFormatter = new MessageFormer(new TimeFormatter(localization), mockPraiseAndCheerMessage.Object, localization);
        var mockTelegramMessageSender = new Mock<ITelegramMessageSender>();
        mockTelegramMessageSender.Setup(_ => _.SendMessage(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SendingResult()
            {
                IsSuccess = true,
            });
        var dateTimeService = new Mock<IDateTimeService>();
        dateTimeService.Setup(_ => _.GetDateTimeUtcNow())
            .Returns(DateTime.Parse("2024-07-24T21:00:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(3))))
            .Returns(DateTime.Parse("2024-07-25T00:01:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(8))))
            .Returns(DateTime.Parse("2024-07-25T05:00:57Z"));
        dateTimeService.Setup(_ => _.GetDateTimeNow(It.Is<TimeSpan>(ts => ts == TimeSpan.FromHours(-5))))
            .Returns(DateTime.Parse("2024-07-24T16:01:57Z"));
        
        var databaseCachedService = new Mock<IDatabaseCachedService>();
        databaseCachedService.Setup(_ => _.TryGetChatId(It.Is<long>(c => c == -1002065988567))).Returns(1);
        databaseCachedService.Setup(_ => _.TryGetChatId(It.Is<int>(c => c == -455396485))).Returns(2);
        
        var sessionRecordsRepository = new Mock<ISessionRecordRepository>();
        sessionRecordsRepository
            .Setup(_ => _.TotalTodayMinutesForChat(It.Is<int>(c => c == 1), It.IsAny<DateTime>()))
            .ReturnsAsync(TimeSpan.FromMinutes(123));
        sessionRecordsRepository
            .Setup(_ => _.TotalTodayMinutesForChat(It.Is<int>(c => c == 2), It.IsAny<DateTime>()))
            .ReturnsAsync(TimeSpan.Zero);
        
        var chatRepository = new Mock<IChatRepository>();
        chatRepository
            .Setup(_ => _.ListAllWithUsersAsync())
            .ReturnsAsync(GetMockChats(LocalizationService.RU_LANGUAGE));
        
        var calculateResultService = new CalculateResultService(
            messageFormatter,
            mockTelegramMessageSender.Object,
            new CalculateContinuouslyService(new DateTimeService()),
            dateTimeService.Object,
            Mock.Of<ILogger<CalculateResultService>>(),
            sessionRecordsRepository.Object,
            databaseCachedService.Object,
            chatRepository.Object,
            Mock.Of<IChatUserRepository>());

        var result = await calculateResultService.CalculateTotalResultsAndSend(true);

        chatRepository.Verify(
            _ => _.SaveAsync(),
            Times.Exactly(2));
        
        var expectedMessage = "Общее время медитации 123 \\(2 часа 3 минуты\\)\nНа 197 меньше чем вчера\\. Не сдавайтесь\\! 🙏\n\nМедитируют 3 дня подряд:\n \\- Anna Po \\(@AnnaPot23\\) Всего: 180 минут\n \\- Marina Kovalenko \\(@marina\\_yogina\\) Всего: 14337 минут";
        mockTelegramMessageSender.Verify(
            _ => _.SendMessage(
                It.Is<string>(chatId => chatId == "-1002065988567"),
                It.Is<string>(message => message == expectedMessage),
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        
        Assert.Single(result);
    }
}