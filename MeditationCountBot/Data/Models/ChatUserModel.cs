using System.ComponentModel.DataAnnotations.Schema;

namespace MeditationCountBot.Data.Models;

public class ChatUserModel : BaseEntityModel
{
    [Column("chat_id", TypeName = "integer")]
    public int ChatId { get; set; }
    
    public virtual ChatModel Chat { get; set; }
    
    [Column("user_id", TypeName = "integer")]
    public int UserId { get; set; }
    
    [Column("total_time", TypeName = "TEXT")]
    public TimeSpan TotalTime { get; set; }
    
    [Column("best_continuously_days", TypeName = "integer")]
    public int BestContinuouslyDays { get; set; }
    
    [Column("continuously_days", TypeName = "integer")]
    public int ContinuouslyDays { get; set; }
    
    [Column("backup_continuously_days", TypeName = "integer")]
    public int BackupContinuouslyDays { get; set; }
    
    [Column("last_meditation", TypeName = "timestamp without time zone")]
    public DateTime LastMeditation { get; set; }
    
    /// <summary>
    /// Last date when was continuously days without interrupt
    /// </summary>
    [Column("backup_last_meditation", TypeName = "timestamp without time zone")]
    public DateTime BackupLastMeditation { get; set; }
    
    public virtual UserModel User { get; set; }
}