using System.ComponentModel.DataAnnotations.Schema;

namespace MeditationCountBot.Data.Models;

public class ChatModel : BaseEntityModel
{
    [Column("chat_id", TypeName = "long")]
    public long ChatId { get; set; }
    
    [Column("message_thread_id", TypeName = "integer")]
    public int? MessageThreadId { get; set; }

    [Column("title", TypeName = "character varying")]
    public string? Title { get; set; }
    
    [Column("yesterday_time", TypeName = "TEXT")]
    public TimeSpan YesterdayTime { get; set; }
    
    [Column("total_time", TypeName = "TEXT")]
    public TimeSpan TotalTime { get; set; }
    
    [Column("best_time", TypeName = "TEXT")]
    public TimeSpan BestTime { get; set; }
    
    [Column("timezone", TypeName = "TEXT")]
    public TimeSpan TimeZone { get; set; }
    
    [Column("language", TypeName = "character varying")]
    public string Language { get; set; }
    
    public List<ChatUserModel> Users { get; set; } = new List<ChatUserModel>();
}