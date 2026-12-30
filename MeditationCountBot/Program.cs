using MeditationCountBot.Data.Context;
using MeditationCountBot.Data.Repositories;
using MeditationCountBot.Services;
using MeditationCountBot.Services.Statistic;
using MeditationCountBot.Services.Translate;
using MeditationCountBot.Telegram;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLogging(b =>
{
    var logger = new LoggerConfiguration()
        .MinimumLevel.Debug()
        .WriteTo.File(Path.Combine("../logs", "log.txt"), rollingInterval: RollingInterval.Day)
        .CreateLogger();

    b.AddSerilog(logger);
});

builder.Services.AddControllers();

builder.Services.AddDbContext<MeditationDbContext>(options =>
{
    // options.UseInMemoryDatabase("AmoCrm");
    options.UseSqlite("Data Source=/var/www/meditationbot/data/medditation.db3");
});

builder.Services.AddTransient<ITelegramMessageSender, TelegramMessageSender>();
builder.Services.AddTransient<IJsonLoader, JsonLoader>();
builder.Services.AddTransient<ICalculateContinuouslyService, CalculateContinuouslyService>();
builder.Services.AddTransient<IFreeTextMessageSender, FreeTextMessageSender>();
builder.Services.AddTransient<IReCalculateResultService, ReCalculateResultService>();
builder.Services.AddTransient<ILogReader, LogReader>();
builder.Services.AddTransient<IOldLogReader, OldLogReader>();
builder.Services.AddTransient<ITimeFormatter, TimeFormatter>();
builder.Services.AddTransient<IStatisticService, StatisticService>();

builder.Services.AddTransient<ISyncService, SyncService>();
builder.Services.AddSingleton<IDatabaseCachedService, DatabaseCachedService>();
builder.Services.AddScoped<IDatabaseSaveService, DatabaseSaveService>();

builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IChatUserRepository, ChatUserRepository>();
builder.Services.AddScoped<ISessionRecordRepository, SessionRecordRepository>();

builder.Services.AddTransient<IMessageFormer, MessageFormer>();
builder.Services.AddTransient<ICalculateResultService, CalculateResultService>();
builder.Services.AddTransient<IPraiseAndCheerMessage, PraiseAndCheerMessage>();
builder.Services.AddTransient<IMigrationService, MigrationService>(); // temp service
builder.Services.AddSingleton<ILocalizationService, LocalizationService>();
builder.Services.AddSingleton<ITelegramMessageHandler, TelegramMessageHandler>();
builder.Services.AddSingleton<IMessagesStore, MessagesStore>();
builder.Services.AddSingleton<IDateTimeService, DateTimeService>();
builder.Services.AddSingleton<ICounterService, CounterService>();
builder.Services.AddSingleton<ITelegramBotService, TelegramBotService>();

// builder.Services.AddHostedService<CounterWorker>();

var telegramBotKey = Environment.GetEnvironmentVariable("TELEGRAM_BOT_KEY");
var telegramBotUsername = Environment.GetEnvironmentVariable("TELEGRAM_BOT_USERNAME");

var app = builder.Build();
var telegramBotService = app.Services.GetRequiredService<ITelegramBotService>();
telegramBotService.Initialize(telegramBotKey, telegramBotUsername);
var messagesStore = app.Services.GetRequiredService<IMessagesStore>();
await messagesStore.Initialize();
var counterService = app.Services.GetRequiredService<ICounterService>();
await counterService.Initialize();
// var migrationService = app.Services.GetRequiredService<IMigrationService>();
// await migrationService.Migrate();

app.MapControllers();
app.MapGet("/", () => "Service is started");
app.MapGet("/message", () => "Ok");

InitializeDatabases(app);

app.Run();

void InitializeDatabases(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<MeditationDbContext>();
    context.Database.CanConnect();

    if (context.Database.IsRelational())
    {
        context.Database.Migrate();
    }
    
    var databaseSaveService = scope.ServiceProvider.GetRequiredService<IDatabaseSaveService>();
    databaseSaveService.FillExisting();
}