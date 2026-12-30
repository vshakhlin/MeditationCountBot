using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeditationCountBot.Data.Models;

public class BaseEntityModel
{
    /// <summary>
    /// Id.
    /// </summary>
    [Key]
    [Column("id", TypeName = "integer")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    /// <summary>
    /// When account was created.
    /// </summary>
    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }
        
    /// <summary>
    /// When account was updated.
    /// </summary>
    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// When account was updated.
    /// </summary>
    [Column("deleted_at", TypeName = "timestamp without time zone")]
    public DateTime? DeletedAt { get; set; }
}