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
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var scopeFactory = ServiceScopeFactoryMock(DatabaseSaveServiceMock());

        var telegramMessageHandler = new TelegramMessageHandler(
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
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new TelegramBotClientMock();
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

        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(
                It.IsAny<string>(),
                It.IsAny<List<MessageLog>>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }
    
    [Fact]
    public async Task HandleMessageShouldSavePrevCommandTest()
    {
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new TelegramBotClientMock();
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

        var databaseSaveService = DatabaseSaveServiceMock();
        var scopeFactory = ServiceScopeFactoryMock(databaseSaveService);

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient, new Update()
        {
            Message = new Message()
            {
                Text = "/prev +3",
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

        databaseSaveService.Verify(
            _ => _.SaveSessionRecordPreviousDay(It.IsAny<Message>(), It.IsAny<TimeSpan>()),
            Times.Once);

        mockTelegramBotService.Verify(
            _ => _.SendTextMessageAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleEditedPrevCommandAfterReactionShouldIgnoreTest()
    {
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new TelegramBotClientMock();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");

        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetOrCreateChat(It.IsAny<Chat>()))
            .ReturnsAsync(new ChatModel { Language = "en" });
        databaseSaveService
            .Setup(_ => _.SaveSessionRecordPreviousDay(It.IsAny<Message>(), It.IsAny<TimeSpan>()))
            .ReturnsAsync(true);

        var scopeFactory = ServiceScopeFactoryMock(databaseSaveService);

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            scopeFactory,
            new LocalizationService());

        var originalMessage = new Message()
        {
            MessageId = 200,
            Text = "/prev +10",
            From = new User()
            {
                Id = 453949424,
                IsBot = false,
                FirstName = "beibit",
            },
            Date = DateTime.Parse("2026-11-01T01:20:00Z"),
            Chat = new Chat()
            {
                Id = -1002065988567,
                Type = ChatType.Supergroup,
                Title = "Test",
            },
        };

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient, new Update()
        {
            Message = originalMessage
        }, new CancellationToken());

        var editedAfterReaction = new Message()
        {
            MessageId = 200,
            Text = "/prev +10",
            From = originalMessage.From,
            Date = originalMessage.Date,
            EditDate = DateTime.Parse("2026-11-01T12:03:00Z"),
            Chat = originalMessage.Chat,
        };

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient, new Update()
        {
            EditedMessage = editedAfterReaction
        }, new CancellationToken());

        mockTelegramBotService.Verify(
            _ => _.SendTextMessageAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleReactionUpdateShouldIgnoreTest()
    {
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new TelegramBotClientMock();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        var reactionUpdate = Newtonsoft.Json.JsonConvert.DeserializeObject<Update>("""
            {"update_id":1,"message_reaction":{"chat":{"id":-1002065988567,"type":"supergroup","title":"Test"},"message_id":200,"user":{"id":111,"is_bot":false,"first_name":"Liker"},"date":1793520180,"old_reaction":[],"new_reaction":[{"type":"emoji","emoji":"\uD83D\uDC4D"}]}}
            """);

        await telegramMessageHandler.HandleUpdateAsync(
            mockTelegramBotService.Object,
            mockBotClient,
            reactionUpdate!,
            new CancellationToken());

        mockTelegramBotService.Verify(
            _ => _.SendTextMessageAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
        databaseSaveService.Verify(
            _ => _.SaveSessionRecordPreviousDay(It.IsAny<Message>(), It.IsAny<TimeSpan>()),
            Times.Never);
        databaseSaveService.Verify(
            _ => _.SaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(), It.IsAny<TimeSpan>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleUnchangedEditedMinutesMessageAfterReactionShouldIgnoreTest()
    {
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            EditedMessage = new Message()
            {
                MessageId = 145,
                Text = "+20",
                EditDate = DateTime.Parse("2026-11-01T12:03:00Z"),
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    FirstName = "beibit",
                },
                Date = DateTime.Parse("2024-07-23T18:20:52Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Test",
                },
            }
        }, new CancellationToken());
        mockJsonLoaderForMessagesStore.Verify(
            _ => _.SaveToJsonAsync(It.IsAny<string>(), It.IsAny<List<MessageLog>>(), It.IsAny<string>(), It.IsAny<bool>()),
            Times.Never);
        databaseSaveService.Verify(
            _ => _.ReSaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleReactionOnMinutesMessageMissingFromStoreShouldIgnoreTest()
    {
        var mockJsonLoaderForMessagesStore = new Mock<IJsonLoader>();
        mockJsonLoaderForMessagesStore
            .Setup(_ => _.LoadAllJsons<List<MessageLog>>(It.IsAny<string>()))
            .ReturnsAsync(new Dictionary<string, List<MessageLog>>());
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetSessionRecordByMessageId(It.IsAny<long>(), It.IsAny<int>()))
            .ReturnsAsync(new SessionRecordModel
            {
                Id = 1,
                MessageId = 6693,
                UserId = 888,
                ChatId = 160,
                CountSeconds = TimeSpan.FromMinutes(30).TotalSeconds,
                RecordedAt = DateTime.UtcNow,
            });

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            EditedMessage = new Message()
            {
                MessageId = 6693,
                Text = "Доброе утро!\n+30",
                EditDate = DateTime.Parse("2026-12-30T12:07:06Z"),
                From = new User()
                {
                    Id = 1209549101,
                    IsBot = false,
                    FirstName = "Екатерина",
                    LastName = "Сухова",
                    Username = "EkSuh",
                },
                Date = DateTime.Parse("2026-12-30T02:36:28Z"),
                Chat = new Chat()
                {
                    Id = -1002462891925,
                    Type = ChatType.Supergroup,
                    Title = "8 - 16 июля 2025г. Премиум-ретрит в Карелии",
                },
            }
        }, new CancellationToken());
        databaseSaveService.Verify(
            _ => _.ReSaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleReactionOnMinutesMessageShouldIgnoreWhenDatabaseTimeMatchesTest()
    {
        var mockJsonLoaderForMessagesStore = new Mock<IJsonLoader>();
        mockJsonLoaderForMessagesStore
            .Setup(_ => _.LoadAllJsons<List<MessageLog>>(It.IsAny<string>()))
            .ReturnsAsync(new Dictionary<string, List<MessageLog>>());
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetSessionRecordByMessageId(It.IsAny<long>(), It.IsAny<int>()))
            .ReturnsAsync(new SessionRecordModel
            {
                Id = 1,
                MessageId = 6693,
                UserId = 888,
                ChatId = 160,
                CountSeconds = TimeSpan.FromMinutes(30).TotalSeconds,
                RecordedAt = DateTime.UtcNow,
            });

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            EditedMessage = new Message()
            {
                MessageId = 6693,
                Text = "Доброе утро!\n+30",
                EditDate = DateTime.Parse("2026-12-30T12:07:06Z"),
                From = new User()
                {
                    Id = 1209549101,
                    IsBot = false,
                    FirstName = "Екатерина",
                    LastName = "Сухова",
                    Username = "EkSuh",
                },
                Date = DateTime.Parse("2026-12-30T02:36:28Z"),
                Chat = new Chat()
                {
                    Id = -1002462891925,
                    Type = ChatType.Supergroup,
                    Title = "8 - 16 июля 2025г. Премиум-ретрит в Карелии",
                },
            }
        }, new CancellationToken());
        databaseSaveService.Verify(
            _ => _.ReSaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleRealEditShouldRecountFromDatabaseWhenStoreIsEmptyTest()
    {
        var mockJsonLoaderForMessagesStore = new Mock<IJsonLoader>();
        mockJsonLoaderForMessagesStore
            .Setup(_ => _.LoadAllJsons<List<MessageLog>>(It.IsAny<string>()))
            .ReturnsAsync(new Dictionary<string, List<MessageLog>>());
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetSessionRecordByMessageId(It.IsAny<long>(), It.IsAny<int>()))
            .ReturnsAsync(new SessionRecordModel
            {
                Id = 1,
                MessageId = 145,
                UserId = 1,
                ChatId = 1,
                CountSeconds = TimeSpan.FromMinutes(15).TotalSeconds,
                RecordedAt = DateTime.UtcNow,
            });

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            EditedMessage = new Message()
            {
                MessageId = 145,
                Text = "+30",
                EditDate = DateTime.Parse("2026-11-01T12:03:00Z"),
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    FirstName = "beibit",
                },
                Date = DateTime.Parse("2024-07-23T18:20:52Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Test",
                },
            }
        }, new CancellationToken());

        databaseSaveService.Verify(
            _ => _.ReSaveSessionRecordAndUpdateChatUser(
                It.IsAny<Message>(),
                It.Is<TimeSpan>(time => time == TimeSpan.FromMinutes(30)),
                It.Is<TimeSpan>(diff => diff == TimeSpan.FromMinutes(15))),
            Times.Once);
    }

    [Fact]
    public async Task HandleDuplicateMinutesMessageShouldIgnoreWhenSessionExistsTest()
    {
        var mockJsonLoaderForMessagesStore = new Mock<IJsonLoader>();
        mockJsonLoaderForMessagesStore
            .Setup(_ => _.LoadAllJsons<List<MessageLog>>(It.IsAny<string>()))
            .ReturnsAsync(new Dictionary<string, List<MessageLog>>());
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetOrCreateChat(It.IsAny<Chat>()))
            .ReturnsAsync(new ChatModel { Language = "en" });
        databaseSaveService
            .Setup(_ => _.GetSessionRecordByMessageId(It.IsAny<long>(), It.IsAny<int>()))
            .ReturnsAsync(new SessionRecordModel
            {
                Id = 1,
                MessageId = 145,
                UserId = 1,
                ChatId = 1,
                CountSeconds = TimeSpan.FromMinutes(20).TotalSeconds,
                RecordedAt = DateTime.UtcNow,
            });

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient.Object, new Update()
        {
            Message = new Message()
            {
                MessageId = 145,
                Text = "+20",
                From = new User()
                {
                    Id = 453949424,
                    IsBot = false,
                    FirstName = "beibit",
                },
                Date = DateTime.Parse("2024-07-23T18:20:52Z"),
                Chat = new Chat()
                {
                    Id = -1002065988567,
                    Type = ChatType.Supergroup,
                    Title = "Test",
                },
            }
        }, new CancellationToken());
        databaseSaveService.Verify(
            _ => _.SaveSessionRecordAndUpdateChatUser(It.IsAny<Message>(), It.IsAny<TimeSpan>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleRedeliveredPrevCommandAsNewMessageShouldIgnoreTest()
    {
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new TelegramBotClientMock();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");

        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetOrCreateChat(It.IsAny<Chat>()))
            .ReturnsAsync(new ChatModel { Language = "en" });
        databaseSaveService
            .Setup(_ => _.SaveSessionRecordPreviousDay(It.IsAny<Message>(), It.IsAny<TimeSpan>()))
            .ReturnsAsync(true);

        var telegramMessageHandler = new TelegramMessageHandler(
            Mock.Of<ILogger<TelegramMessageHandler>>(),
            messagesStore,
            ServiceScopeFactoryMock(databaseSaveService),
            new LocalizationService());

        var chat = new Chat()
        {
            Id = -1002065988567,
            Type = ChatType.Supergroup,
            Title = "Test",
        };

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient, new Update()
        {
            Message = new Message()
            {
                MessageId = 200,
                Text = "/prev +10",
                From = new User() { Id = 453949424, IsBot = false, FirstName = "beibit" },
                Date = DateTime.Parse("2026-11-01T01:20:00Z"),
                Chat = chat,
            }
        }, new CancellationToken());

        await telegramMessageHandler.HandleUpdateAsync(mockTelegramBotService.Object, mockBotClient, new Update()
        {
            Message = new Message()
            {
                MessageId = 200,
                Text = "/prev +10",
                EditDate = DateTime.Parse("2026-11-01T12:03:00Z"),
                From = new User() { Id = 111, IsBot = false, FirstName = "Liker" },
                Date = DateTime.Parse("2026-11-01T01:20:00Z"),
                Chat = chat,
            }
        }, new CancellationToken());

        mockTelegramBotService.Verify(
            _ => _.SendTextMessageAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Once);
        databaseSaveService.Verify(
            _ => _.SaveSessionRecordPreviousDay(It.IsAny<Message>(), It.IsAny<TimeSpan>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleMessageShouldSaveToMessagesStoreTest()
    {
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var scopeFactory = ServiceScopeFactoryMock(DatabaseSaveServiceMock());

        var telegramMessageHandler = new TelegramMessageHandler(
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
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");
        var databaseSaveService = DatabaseSaveServiceMock();
        var scopeFactory = ServiceScopeFactoryMock(databaseSaveService);

        var telegramMessageHandler = new TelegramMessageHandler(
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
        var mockJsonLoaderForMessagesStore = GetMockJsonLoaderForMessagesStore();
        var mockBotClient = new Mock<ITelegramBotClient>();
        var messagesStore = new MessagesStore(mockJsonLoaderForMessagesStore.Object);
        await messagesStore.Initialize();
        var mockTelegramBotService = new Mock<ITelegramBotService>();
        mockTelegramBotService.SetupGet(_ => _.BotUsername).Returns("usernamebot");

        var databaseSaveService = DatabaseSaveServiceMock();
        databaseSaveService
            .Setup(_ => _.GetSessionRecordByMessageId(It.IsAny<long>(), It.Is<int>(id => id == 146)))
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