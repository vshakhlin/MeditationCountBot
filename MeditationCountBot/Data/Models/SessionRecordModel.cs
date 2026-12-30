using System.ComponentModel.DataAnnotations.Schema;

namespace MeditationCountBot.Data.Models;

public class SessionRecordModel : BaseEntityModel
{
    [Column("chat_id", TypeName = "integer")]
    public int ChatId { get; set; }
    
    public virtual ChatModel Chat { get; set; }
    
    [Column("user_id", TypeName = "integer")]
    public int UserId { get; set; }
    
    public virtual UserModel User { get; set; }
    
    [Column("message_id", TypeName = "long")]
    public long? MessageId { get; set; }
    
    [Column("count_seconds", TypeName = "double")]
    public double CountSeconds { get; set; }
    
    [Column("recorded_at", TypeName = "timestamp without time zone")]
    public DateTime RecordedAt { get; set; }
}