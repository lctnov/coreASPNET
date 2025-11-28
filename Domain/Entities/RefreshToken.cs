using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

[Table("refresh_tokens")]
public class RefreshToken
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Required]
    [Column("token")]
    public string Token { get; set; }

    [Column("expires")]
    public DateTime Expires { get; set; }

    [NotMapped]
    public bool IsExpired => DateTime.UtcNow >= Expires;

    [Column("created")]
    public DateTime Created { get; set; }

    [Column("created_by_ip")]
    public string CreatedByIp { get; set; }

    [Column("revoked")]
    public DateTime? Revoked { get; set; }

    [Column("revoked_by_ip")]
    public string RevokedByIp { get; set; }

    [Column("replaced_by_token")]
    public string ReplacedByToken { get; set; }

    [NotMapped]
    public bool IsRevoked => Revoked != null;

    // Foreign Key
    [Column("user_id")]
    public Guid UserId { get; set; }

    // Navigation property
    [ForeignKey("UserId")]
    public User User { get; set; }
}