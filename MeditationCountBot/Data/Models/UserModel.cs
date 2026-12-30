using System.ComponentModel.DataAnnotations.Schema;

namespace MeditationCountBot.Data.Models;

public class UserModel : BaseEntityModel
{
    [Column("user_id", TypeName = "long")]
    public long UserId { get; set; }
    
    [Column("avatar_url", TypeName = "character varying")]
    public string? AvatarUrl { get; set; }
    
    [Column("first_name", TypeName = "character varying")]
    public string? FirstName { get; set; }
    
    [Column("last_name", TypeName = "character varying")]
    public string? LastName { get; set; }
    
    [Column("username", TypeName = "character varying")]
    public string? Username { get; set; }
}