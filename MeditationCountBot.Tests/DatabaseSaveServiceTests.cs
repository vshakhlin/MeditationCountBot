using System.Linq.Expressions;
using MeditationCountBot.Data.Models;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeditationCountBot.Tests;

public class DatabaseSaveServiceTests
{
    private List<ChatUserModel> GetMockChatUsers()
    {
        return
        [
            new ChatUserModel()
            {
                Id = 1,
                TotalTime = TimeSpan.FromMinutes(60),
                ContinuouslyDays = 1,
                LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z")
            },

            new ChatUserModel()
            {
                Id = 2,
                TotalTime = TimeSpan.FromMinutes(180),
                ContinuouslyDays = 0,
                LastMeditation = DateTime.Parse("2024-07-24T09:38:57Z")
            }
        ];
    }
    
    private List<UserModel> GetMockUsers()
    {
        return
        [
            new UserModel()
            {
                Id = 1,
                UserId = 453949424,
                LastName = "akbayev",
                FirstName = "beibit",
                Username = null,
            },

            new UserModel()
            {
                Id = 2,
                UserId = 1083580632,
                LastName = "Po",
                FirstName = "Anna",
                Username = "AnnaPot23",
            }
        ];
    }
    
    private List<ChatModel> GetMockChats()
    {
        return new List<ChatModel>()
        {
            new ChatModel()
            {
                Id = 1,
                ChatId = -1002065988567,
                BestTime = TimeSpan.FromMinutes(480),
                YesterdayTime = TimeSpan.FromMinutes(320),
                TimeZone = TimeSpan.FromHours(3),
                Users = new List<ChatUserModel>()
                {
                    new ChatUserModel()
                    {
                        Id = 1,
                        UserId = 1,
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
                        LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
                    },
                    new ChatUserModel()
                    {
                        Id = 2,
                        UserId = 2,
                        User = new UserModel()
                        {
                            Id = 2,
                            UserId = 1083580632,
                            LastName = "Po",
                            FirstName = "Anna",
                            Username = "AnnaPot23",
                        },
                        TotalTime = TimeSpan.FromMinutes(180),
                        ContinuouslyDays = 0,
                        LastMeditation = DateTime.Parse("2024-07-23T18:20:52Z"),
                        BackupContinuouslyDays = 20,
                        BackupLastMeditation = DateTime.Parse("2024-07-23T18:20:52Z")
                    }
                }
            }
        };
    }

    public Message GetMockMessage()
    {
        return new Message()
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
        };
    }

    [Fact]
    public async Task FillExistingTest()
    {
        var mockChatRepository = new Mock<IChatRepository>();
        mockChatRepository.Setup(_ => _.ListAllReadOnlyAsync()).ReturnsAsync(GetMockChats());
        var mockChatUserRepository = new Mock<IChatUserRepository>();
        mockChatUserRepository.Setup(_ => _.ListAllReadOnlyAsync()).ReturnsAsync(GetMockChatUsers());
        var mockUserRepository = new Mock<IUserRepository>();
        mockUserRepository.Setup(_ => _.ListAllReadOnlyAsync()).ReturnsAsync(GetMockUsers());

        var mockDatabaseCachedService = new Mock<IDatabaseCachedService>();
        
        var databaseSaveService = new DatabaseSaveService(
            Mock.Of<ILogger<DatabaseSaveService>>(),
            mockChatRepository.Object,
            mockUserRepository.Object,
            mockChatUserRepository.Object,
            Mock.Of<ISessionRecordRepository>(),
            mockDatabaseCachedService.Object);

        await databaseSaveService.FillExisting();

        mockDatabaseCachedService.Verify(
            _ => _.TryAddChat(It.IsAny<long>(), It.IsAny<int>()),
            Times.Exactly(1));
        
        mockDatabaseCachedService.Verify(
            _ => _.TryAddChatUser(It.IsAny<string>(), It.IsAny<int>()),
            Times.Exactly(2));
        
        mockDatabaseCachedService.Verify(
            _ => _.TryAddUser(It.IsAny<long>(), It.IsAny<int>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task CreateUserAndChatsIfNotExistsTest()
    {
        var mockChatRepository = new Mock<IChatRepository>();
        mockChatRepository.Setup(_ => _.AddAsync(It.IsAny<ChatModel>())).ReturnsAsync(GetMockChats()[0]);
        var mockChatUserRepository = new Mock<IChatUserRepository>();
        mockChatUserRepository.Setup(_ => _.AddAsync(It.IsAny<ChatUserModel>())).ReturnsAsync(GetMockChatUsers()[0]);
        var mockUserRepository = new Mock<IUserRepository>();
        mockUserRepository.Setup(_ => _.AddAsync(It.IsAny<UserModel>())).ReturnsAsync(GetMockUsers()[0]);

        var mockDatabaseCachedService = new Mock<IDatabaseCachedService>();
        
        mockDatabaseCachedService.Setup(_ => _.IsEmpty()).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.ContainsChat(It.IsAny<long>())).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.ContainsUser(It.IsAny<long>())).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.ContainsChatUser(It.IsAny<string>())).Returns(false);
        
        var databaseSaveService = new DatabaseSaveService(
            Mock.Of<ILogger<DatabaseSaveService>>(),
            mockChatRepository.Object,
            mockUserRepository.Object,
            mockChatUserRepository.Object,
            Mock.Of<ISessionRecordRepository>(),
            mockDatabaseCachedService.Object);

        await databaseSaveService.SaveSessionRecordAndUpdateChatUser(GetMockMessage(), TimeSpan.FromMinutes(20));

        mockChatRepository.Verify(
            _ => _.AddAsync(It.IsAny<ChatModel>()),
            Times.Once);
        
        mockChatUserRepository.Verify(
            _ => _.AddAsync(It.IsAny<ChatUserModel>()),
            Times.Once);
        
        mockUserRepository.Verify(
            _ => _.AddAsync(It.IsAny<UserModel>()),
            Times.Once);
    }

    [Fact]
    public async Task SaveSessionRecordAndUpdateChatUserTest()
    {
        var chat = GetMockChats()[0];
        var mockChatRepository = new Mock<IChatRepository>();
        mockChatRepository.Setup(_ => _.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(chat);
        var mockChatUserRepository = new Mock<IChatUserRepository>();
        mockChatUserRepository.Setup(_ => _.FirstOrDefaultAsync(It.IsAny<Expression<Func<ChatUserModel,bool>>>())).ReturnsAsync(chat.Users[0]);
        var mockUserRepository = new Mock<IUserRepository>();

        var mockDatabaseCachedService = new Mock<IDatabaseCachedService>();
        mockDatabaseCachedService.Setup(_ => _.IsEmpty()).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.TryGetChatId(It.IsAny<long>())).Returns(1);
        mockDatabaseCachedService.Setup(_ => _.TryGetUserId(It.IsAny<long>())).Returns(1);
        
        mockDatabaseCachedService.Setup(_ => _.ContainsChat(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsUser(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsChatUser(It.IsAny<string>())).Returns(true);
        
        var mockSessionRecordRepository = new Mock<ISessionRecordRepository>();
        
        var databaseSaveService = new DatabaseSaveService(
            Mock.Of<ILogger<DatabaseSaveService>>(),
            mockChatRepository.Object,
            mockUserRepository.Object,
            mockChatUserRepository.Object,
            mockSessionRecordRepository.Object,
            mockDatabaseCachedService.Object);

        var message = GetMockMessage();
        
        await databaseSaveService.SaveSessionRecordAndUpdateChatUser(message, TimeSpan.FromMinutes(20));
        
        mockChatUserRepository.Verify(
            _ => _.SaveAsync(),
            Times.Once);
        
        Assert.Equal(TimeSpan.FromMinutes(80), chat.Users[0].TotalTime);
        Assert.Equal(DateTime.Parse("2024-07-24T09:38:57Z"), chat.Users[0].LastMeditation);
        
        mockSessionRecordRepository.Verify(
            _ => _.UpsertAsync(It.Is<SessionRecordModel>(s => s.ChatId == 1 
                                                              && s.UserId == 1 
                                                              && s.CountSeconds == 20 * 60 
                                                              &&  s.RecordedAt == DateTime.Parse("2024-07-24T09:38:57Z")),
                It.IsAny<Expression<Func<SessionRecordModel, bool>>>()),
            Times.Once);
    }
    
    [Fact]
    public async Task ReSaveSessionRecordAndUpdateChatUserTest()
    {
        var chat = GetMockChats()[0];
        var mockChatRepository = new Mock<IChatRepository>();
        mockChatRepository.Setup(_ => _.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(chat);
        var mockChatUserRepository = new Mock<IChatUserRepository>();
        mockChatUserRepository.Setup(_ => _.FirstOrDefaultAsync(It.IsAny<Expression<Func<ChatUserModel,bool>>>())).ReturnsAsync(chat.Users[0]);
        var mockUserRepository = new Mock<IUserRepository>();

        var mockDatabaseCachedService = new Mock<IDatabaseCachedService>();
        mockDatabaseCachedService.Setup(_ => _.IsEmpty()).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.TryGetChatId(It.IsAny<long>())).Returns(1);
        mockDatabaseCachedService.Setup(_ => _.TryGetUserId(It.IsAny<long>())).Returns(1);
        
        mockDatabaseCachedService.Setup(_ => _.ContainsChat(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsUser(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsChatUser(It.IsAny<string>())).Returns(true);
        
        var mockSessionRecordRepository = new Mock<ISessionRecordRepository>();
        
        var databaseSaveService = new DatabaseSaveService(
            Mock.Of<ILogger<DatabaseSaveService>>(),
            mockChatRepository.Object,
            mockUserRepository.Object,
            mockChatUserRepository.Object,
            mockSessionRecordRepository.Object,
            mockDatabaseCachedService.Object);

        var message = GetMockMessage();
        
        await databaseSaveService.ReSaveSessionRecordAndUpdateChatUser(message, TimeSpan.FromMinutes(25), TimeSpan.FromMinutes(5));
        
        mockChatUserRepository.Verify(
            _ => _.SaveAsync(),
            Times.Once);
        
        Assert.Equal(TimeSpan.FromMinutes(65), chat.Users[0].TotalTime);
        Assert.Equal(DateTime.Parse("2024-07-23T18:20:52Z"), chat.Users[0].LastMeditation);
        
        mockSessionRecordRepository.Verify(
            _ => _.UpsertAsync(It.Is<SessionRecordModel>(s => s.ChatId == 1 
                                                              && s.UserId == 1 
                                                              && s.CountSeconds == 25 * 60 
                                                              && s.RecordedAt == DateTime.MinValue), // should not set for edit
                It.IsAny<Expression<Func<SessionRecordModel, bool>>>()),
            Times.Once);
    }
    
    [Theory]
    [InlineData("2024-07-22T06:38:57Z")]
    [InlineData("2024-07-21T09:38:57Z")]
    [InlineData("2024-07-22T09:37:57Z")]
    [InlineData("2024-07-20T09:37:57Z")]
    public async Task SaveSessionRecordPreviousDayMoreThan48HourTest(string dateTimeCheck)
    {
        var chat = GetMockChats()[0];
        var chatUser = chat.Users[1];
        chatUser.BackupLastMeditation = DateTime.Parse(dateTimeCheck);
        var mockChatRepository = new Mock<IChatRepository>();
        mockChatRepository.Setup(_ => _.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(chat);
        var mockChatUserRepository = new Mock<IChatUserRepository>();
        mockChatUserRepository.Setup(_ => _.FirstOrDefaultAsync(It.IsAny<Expression<Func<ChatUserModel,bool>>>())).ReturnsAsync(chatUser);
        var mockUserRepository = new Mock<IUserRepository>();

        var mockDatabaseCachedService = new Mock<IDatabaseCachedService>();
        mockDatabaseCachedService.Setup(_ => _.IsEmpty()).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.TryGetChatId(It.IsAny<long>())).Returns(1);
        mockDatabaseCachedService.Setup(_ => _.TryGetUserId(It.IsAny<long>())).Returns(1);
        
        mockDatabaseCachedService.Setup(_ => _.ContainsChat(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsUser(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsChatUser(It.IsAny<string>())).Returns(true);
        
        var mockSessionRecordRepository = new Mock<ISessionRecordRepository>();
        
        var databaseSaveService = new DatabaseSaveService(
            Mock.Of<ILogger<DatabaseSaveService>>(),
            mockChatRepository.Object,
            mockUserRepository.Object,
            mockChatUserRepository.Object,
            mockSessionRecordRepository.Object,
            mockDatabaseCachedService.Object);

        var message = GetMockMessage();
        
        var result = await databaseSaveService.SaveSessionRecordPreviousDay(message, TimeSpan.FromMinutes(20));
        Assert.False(result);
        
        mockChatUserRepository.Verify(
            _ => _.SaveAsync(),
            Times.Never);
        
        mockSessionRecordRepository.Verify(
            _ => _.UpsertAsync(It.IsAny<SessionRecordModel>(),
                It.IsAny<Expression<Func<SessionRecordModel, bool>>>()),
            Times.Never);
    }
    
    [Fact]
    public async Task SaveSessionRecordPreviousDayTest()
    {
        var chat = GetMockChats()[0];
        var chatUser = chat.Users[1];
        chatUser.BackupLastMeditation = DateTime.Parse("2024-07-23T23:59:57Z");
        var mockChatRepository = new Mock<IChatRepository>();
        mockChatRepository.Setup(_ => _.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(chat);
        var mockChatUserRepository = new Mock<IChatUserRepository>();
        mockChatUserRepository.Setup(_ => _.FirstOrDefaultAsync(It.IsAny<Expression<Func<ChatUserModel,bool>>>())).ReturnsAsync(chatUser);
        var mockUserRepository = new Mock<IUserRepository>();

        var mockDatabaseCachedService = new Mock<IDatabaseCachedService>();
        mockDatabaseCachedService.Setup(_ => _.IsEmpty()).Returns(false);
        mockDatabaseCachedService.Setup(_ => _.TryGetChatId(It.IsAny<long>())).Returns(1);
        mockDatabaseCachedService.Setup(_ => _.TryGetUserId(It.IsAny<long>())).Returns(1);
        
        mockDatabaseCachedService.Setup(_ => _.ContainsChat(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsUser(It.IsAny<long>())).Returns(true);
        mockDatabaseCachedService.Setup(_ => _.ContainsChatUser(It.IsAny<string>())).Returns(true);
        
        var mockSessionRecordRepository = new Mock<ISessionRecordRepository>();
        
        var databaseSaveService = new DatabaseSaveService(
            Mock.Of<ILogger<DatabaseSaveService>>(),
            mockChatRepository.Object,
            mockUserRepository.Object,
            mockChatUserRepository.Object,
            mockSessionRecordRepository.Object,
            mockDatabaseCachedService.Object);

        var message = GetMockMessage();
        
        var result = await databaseSaveService.SaveSessionRecordPreviousDay(message, TimeSpan.FromMinutes(20));
        Assert.True(result);
        
        mockChatUserRepository.Verify(
            _ => _.SaveAsync(),
            Times.Once);
        
        Assert.Equal(21, chatUser.ContinuouslyDays);
        Assert.Equal(DateTime.Parse("2024-07-23T23:59:57Z"), chatUser.LastMeditation);
        
        mockSessionRecordRepository.Verify(
            _ => _.UpsertAsync(It.Is<SessionRecordModel>(s => s.ChatId == 1 
                                                              && s.UserId == 2 
                                                              && s.CountSeconds == 20 * 60 
                                                              && s.RecordedAt == DateTime.Parse("2024-07-23T09:38:57Z")), // should not set for edit
                It.IsAny<Expression<Func<SessionRecordModel, bool>>>()),
            Times.Once);
    }
}