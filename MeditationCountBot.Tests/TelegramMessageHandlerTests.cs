using System.Globalization;
using MeditationCountBot.Data.Models;
using MeditationCountBot.Dto;
using MeditationCountBot.Services;
using MeditationCountBot.Services.Translate;
using MeditationCountBot.Telegram;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeditationCountBot.Tests;

public class TelegramMessageHandlerTests
{
    private Dictionary<string, CounterDto> GetMockDict()
    {
        return new Dictionary<string, CounterDto>()
        {
            {
                "-1002065988567", new CounterDto()
                {
                    ChatId = "-1002065988567",
                    Best = TimeSpan.FromMinutes(480),
                    Yesterday = TimeSpan.FromMinutes(320),
                    Today = TimeSpan.FromMinutes(60),
                    Settings = new SettingsDto()
                    {
                        TimeZone = TimeSpan.FromHours(3),
                    },
                    Participants = new List<ParticipantDto>()
                    {
                        new ParticipantDto()
                        {
                            Id = 453949424,
                            LastName = "akbayev",
                            FirstName = "beibit",
                            Username = null,
                            Total = TimeSpan.FromMinutes(60),
                            ContinuouslyDays = 1,
                            LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z")
                        },
                        new ParticipantDto()
                        {
                            Id = 1083580632,
                            LastName = "Po",
                            FirstName = "Anna",
                            Username = "AnnaPot23",
                            Total = TimeSpan.FromMinutes(180),
                            ContinuouslyDays = 0,
                            LastMeditation = DateTime.Parse("2024-07-24T09:38:57Z")
                        }
                    }
                }
            }
        };
    }

    private Dictionary<string, List<MessageLog>> GetMockMessagesDict()
    {
        return new Dictionary<string, List<MessageLog>>()
        {
            {
                "-1002065988567", new List<MessageLog>()
                {
                    new MessageLog()
                    {
                        MessageId = 145,
                        Text = "+20",
                        Time = TimeSpan.FromMinutes(20),
                        TotalTime = TimeSpan.FromMinutes(60),
                        MessageDate = DateTime.Parse("2024-07-23T18:20:52Z")
                    },
                    new MessageLog()
                    {
                        MessageId = 146,
                        Text = "Всем доброе утро! 20",
                        Time = TimeSpan.Zero,
                        TotalTime = TimeSpan.FromMinutes(60),
                        MessageDate = DateTime.Parse("2024-07-23T18:22:52Z")
                    }
                }
            }
        };
    }

    private Mock<IJsonLoader> GetMockJsonLoader()
    {
        var mockJsonLoader = new Mock<IJsonLoader>();
        mockJsonLoader
            .Setup(_ => _.LoadAllJsons<CounterDto>(It.IsAny<string>()))
            .ReturnsAsync(GetMockDict());
        return mockJsonLoader;
    }

    private Mock<IJsonLoader> GetMockJsonLoaderForMessagesStore()
    {
        var mockJsonLoader = new Mock<IJsonLoader>();
        mockJsonLoader
            .Setup(_ => _.LoadAllJsons<List<MessageLog>>(It.IsAny<string>()))
            .ReturnsAsync(GetMockMessagesDict());
        return mockJsonLoader;
    }

    private Mock<IDatabaseSaveService> DatabaseSaveServiceMock()
    {
        return new Mock<IDatabaseSaveService>();
    }
    
    private IServiceScopeFactory ServiceScopeFactoryMock(Mock<IDatabaseSaveService> databaseSaveServiceMock)
    {
        var serviceCollection = new ServiceCollection();

        // Add any DI stuff here:
        serviceCollection.AddScoped<IDatabaseSaveService>(_ => databaseSaveServiceMock.Object);

        // Create the ServiceProvider
        var serviceProvider = serviceCollection.BuildServiceProvider();

        // serviceScopeMock will contain my ServiceProvider
        var serviceScopeMock = new Mock<IServiceScope>();
        serviceScopeMock.SetupGet<IServiceProvider>(s => s.ServiceProvider)
            .Returns(serviceProvider);

        // serviceScopeFactoryMock will contain my serviceScopeMock
        var serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        serviceScopeFactoryMock.Setup(s => s.CreateScope())
            .Returns(serviceScopeMock.Object);

        return serviceScopeFactoryMock.Object;
    }

    [Fact]
    public async Task HandleMessageShouldSendStartMessageTest()
    {
        var mockJsonLoader = GetMockJsonLoader();
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockDateTimeService = new Mock<IDateTimeService>();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var counterService = new CounterService(mockJsonLoader.Object, mockDateTimeService.Object);
        await counterService.Initialize();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var scopeFactory = ServiceScopeFactoryMock(DatabaseSaveServiceMock());

        var telegramMessageHandler = new TelegramMessageHandler(
            counterService,
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            Message = new Message()
            {
                Text = $"/start",
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    LastName = "akbayev",
                    FirstName = "beibit",
                    Username = null,
                },
                Date = DateTime.Parse("2024-07-24T09:38:57Z"),
                Chat = new Chat()
                {
                    Id = 115601429,
                    Type = ChatType.Private,
                    Title = "akbayev beibit",
                },
            }
        }, new CancellationToken());

        mockTelegramBotService.Verify(
            _ => _.SendStartOrHelpMessageAsync(It.Is<long>(chatId => chatId == 115601429), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);

        mockJsonLoader.Verify(
            _ => _.SaveToJsonAsync(It.IsAny<string>(), It.IsAny<CounterDto>(), It.IsAny<string>(), It.IsAny<bool>()),
            Times.Never);

        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.IsAny<List<MessageLog>>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleMessageShouldSendInstructionMessageTest()
    {
        var mockJsonLoader = GetMockJsonLoader();
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockDateTimeService = new Mock<IDateTimeService>();
        var mockBotClient = new TelegramBotClientMock();

        var counterService = new CounterService(mockJsonLoader.Object, mockDateTimeService.Object);
        await counterService.Initialize();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var admin = new ChatMemberAdministrator
        {
            User = new User()
            {
                Id = 453949424,
                IsBot = false,
                LastName = "akbayev",
                FirstName = "beibit",
                Username = null,
            }
        };
        mockTelegramBotService.Setup(_ => _.GetChatAdministratorsAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([admin]);

        var scopeFactory = ServiceScopeFactoryMock(DatabaseSaveServiceMock());

        var telegramMessageHandler = new TelegramMessageHandler(
            counterService,
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient, new Update()
        {
            Message = new Message()
            {
                Text = "usernamebot /help",
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    LastName = "akbayev",
                    FirstName = "beibit",
                    Username = null,
                },
                Date = DateTime.Parse("2024-07-24T09:38:57Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Ретрит на АЛТАЕ 11-18",
                },
            }
        }, new CancellationToken());


        mockTelegramBotService.Verify(
            _ => _.SendInstructionMessageAsync(
                It.Is<long>(chatId => chatId == -1002065988567),
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()), 
            Times.Once);

        mockJsonLoader.Verify(
            _ => _.SaveToJsonAsync(It.IsAny<string>(), It.IsAny<CounterDto>(), It.IsAny<string>(), It.IsAny<bool>()),
            Times.Never);

        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.IsAny<List<MessageLog>>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleMessageShouldSaveToMessagesStoreTest()
    {
        var mockJsonLoader = GetMockJsonLoader();
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockDateTimeService = new Mock<IDateTimeService>();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var counterService = new CounterService(mockJsonLoader.Object, mockDateTimeService.Object);
        await counterService.Initialize();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var scopeFactory = ServiceScopeFactoryMock(DatabaseSaveServiceMock());

        var telegramMessageHandler = new TelegramMessageHandler(
            counterService,
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            Message = new Message()
            {
                Text = "Всем доброе утро!",
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    LastName = "akbayev",
                    FirstName = "beibit",
                    Username = null,
                },
                Date = DateTime.Parse("2024-07-24T09:38:57Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Ретрит на АЛТАЕ 11-18",
                },
            }
        }, new CancellationToken());

        mockJsonLoader.Verify(
            _ => _.SaveToJsonAsync(It.IsAny<string>(), It.IsAny<CounterDto>(), It.IsAny<string>(), It.IsAny<bool>()),
            Times.Never);

        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.Is<List<MessageLog>>(messages =>
                    messages.Count == 3 && messages[2].Text == "Всем доброе утро!" &&
                    messages[2].Time == TimeSpan.Zero),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleMessageShouldUpdateCounterTest()
    {
        var mockJsonLoader = GetMockJsonLoader();
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockDateTimeService = new Mock<IDateTimeService>();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var counterService = new CounterService(mockJsonLoader.Object, mockDateTimeService.Object);
        await counterService.Initialize();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();
        var scopeFactory = ServiceScopeFactoryMock(databaseSaveService);

        var telegramMessageHandler = new TelegramMessageHandler(
            counterService,
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            Message = new Message()
            {
                Text = "Доброе утро! +20",
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    LastName = "akbayev",
                    FirstName = "beibit",
                    Username = null,
                },
                Date = DateTime.Parse("2024-07-24T09:38:57Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Ретрит на АЛТАЕ 11-18",
                },
            }
        }, new CancellationToken());

        mockJsonLoader.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.Is<CounterDto>(counter => counter.Today == TimeSpan.FromMinutes(80)),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Once);

        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.Is<List<MessageLog>>(messages =>
                    messages.Count == 3 && messages[2].Text == "Доброе утро! +20" &&
                    messages[2].Time == TimeSpan.FromMinutes(20)),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Once);

        databaseSaveService.Verify(_ =>
                _.SaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(),
                    It.Is<TimeSpan>(t => t == TimeSpan.FromMinutes(20))),
            Times.Once);
    }

    [Fact]
    public async Task HandleMessageShouldUpdateCounterWhenEditMessageTest()
    {
        var mockJsonLoader = GetMockJsonLoader();
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockDateTimeService = new Mock<IDateTimeService>();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var counterService = new CounterService(mockJsonLoader.Object, mockDateTimeService.Object);
        await counterService.Initialize();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");

        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetSessionRecordByMessageId(It.Is<int>(id => id == 146)))
            .ReturnsAsync(new SessionRecordModel()
            {
                Id = 1,
                MessageId = 146,
                UserId = 1,
                ChatId = 1,
                CountSeconds = 0,
                RecordedAt = DateTime.UtcNow,
            });

        var scopeFactory = ServiceScopeFactoryMock(databaseSaveService);

        var telegramMessageHandler = new TelegramMessageHandler(
            counterService,
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            EditedMessage = new Message()
            {
                MessageId = 146,
                Text = "Доброе утро! +20",
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    LastName = "akbayev",
                    FirstName = "beibit",
                    Username = null,
                },
                Date = DateTime.Parse("2024-07-24T09:38:57Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Ретрит на АЛТАЕ 11-18",
                },
            }
        }, new CancellationToken());

        mockJsonLoader.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.Is<CounterDto>(counter => counter.Today == TimeSpan.FromMinutes(80)),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Once);

        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.Is<List<MessageLog>>(messages =>
                    messages.Count == 2 && messages[1].Text == "Доброе утро! +20" &&
                    messages[1].Time == TimeSpan.FromMinutes(20)),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Once);
        
        databaseSaveService.Verify(_ => 
                _.ReSaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(), It.Is<TimeSpan>(time => time == TimeSpan.FromMinutes(20)), It.Is<TimeSpan>(time => time == TimeSpan.FromMinutes(20))),
            Times.Once);
    }
    
    [Fact]
    public async Task TimeSpanTest()
    {
        var time1 = TimeSpan.FromMinutes(5984);
        var time2 = TimeSpan.FromMinutes(15);
        time1 += time2;
        Assert.Equal(5999, time1.TotalMinutes);

        // var date1 = DateTime.Now;
        // Assert.Equal("", date1.AddHours(-24).ToString());
        
        var time_1_1 = TimeSpan.Parse("9.08:28:00", CultureInfo.GetCultureInfo("ru-RU"));
        var time_1_2 = TimeSpan.Parse("3.17:56:00", CultureInfo.GetCultureInfo("ru-RU"));
        var time_1_3 = TimeSpan.Parse("3.09:13:00", CultureInfo.GetCultureInfo("ru-RU"));
        var time_1_4 = TimeSpan.Parse("3.17:15:00", CultureInfo.GetCultureInfo("ru-RU"));

        Assert.Equal(13468, time_1_1.TotalMinutes);
        Assert.Equal(5396, time_1_2.TotalMinutes);
        Assert.Equal(4873, time_1_3.TotalMinutes);
        Assert.Equal(5355, time_1_4.TotalMinutes);
        time_1_2 += time2;
        Assert.Equal(5411, time_1_2.TotalMinutes);
        Assert.True(time_1_1 == TimeSpan.FromMinutes(13468));

        // var localization = new LocalizationService();
        // Assert.Equal("4162",localization.GetTranslateText(
        //     "ru",
        //     "TotalUserTime",
        //     TimeSpan.Parse("2.21:22:00").TotalMinutes));
        Assert.Equal(4162, TimeSpan.Parse("2.21:22:00").TotalMinutes);
        Assert.Equal(3406, TimeSpan.Parse("2.08:46:00").TotalMinutes);
        Assert.Equal(6166, TimeSpan.Parse("4.06:46:00").TotalMinutes);
        Assert.Equal(2940, TimeSpan.Parse("2.01:00:00").TotalMinutes);
        Assert.Equal(2888, TimeSpan.Parse("2.00:08:00").TotalMinutes);
        Assert.Equal(4973, TimeSpan.Parse("3.10:53:00").TotalMinutes);
        Assert.Equal(2780, TimeSpan.Parse("1.22:20:00").TotalMinutes);
        Assert.Equal(2646, TimeSpan.Parse("1.20:06:00").TotalMinutes);
        Assert.Equal(2736, TimeSpan.Parse("1.21:36:00").TotalMinutes);
        Assert.Equal(362,  TimeSpan.Parse("06:02:00").TotalMinutes);
        Assert.Equal(1974, TimeSpan.Parse("1.08:54:00").TotalMinutes);
        Assert.Equal(2333, TimeSpan.Parse("1.14:53:00").TotalMinutes);
        Assert.Equal(943,  TimeSpan.Parse("15:43:00").TotalMinutes);
        Assert.Equal(2021, TimeSpan.Parse("1.09:41:00").TotalMinutes);
        Assert.Equal(1553, TimeSpan.Parse("1.01:53:00").TotalMinutes);
        Assert.Equal(1813, TimeSpan.Parse("1.06:13:00").TotalMinutes);
        Assert.Equal(1443, TimeSpan.Parse("1.00:03:00").TotalMinutes);
        Assert.Equal(909,  TimeSpan.Parse("15:09:00").TotalMinutes);
        Assert.Equal(1507, TimeSpan.Parse("1.01:07:00").TotalMinutes);
        Assert.Equal(915,  TimeSpan.Parse("15:15:00").TotalMinutes);
        Assert.Equal(1730, TimeSpan.Parse("1.04:50:00").TotalMinutes);
        Assert.Equal(496,  TimeSpan.Parse("08:16:00").TotalMinutes);
        Assert.Equal(914,  TimeSpan.Parse("15:14:00").TotalMinutes);
        Assert.Equal(120,  TimeSpan.Parse("02:00:00").TotalMinutes);
        Assert.Equal(534,  TimeSpan.Parse("08:54:00").TotalMinutes);
        Assert.Equal(310,  TimeSpan.Parse("05:10:00").TotalMinutes);
        Assert.Equal(220,  TimeSpan.Parse("03:40:00").TotalMinutes);
        Assert.Equal(35,   TimeSpan.Parse("00:35:00").TotalMinutes);
        Assert.Equal(90,   TimeSpan.Parse("01:30:00").TotalMinutes);
        Assert.Equal(30,   TimeSpan.Parse("00:30:00").TotalMinutes);
    }
}