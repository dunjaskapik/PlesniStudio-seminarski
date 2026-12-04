using System.ComponentModel.DataAnnotations;

namespace PlesniStudioDAL.Entities;

public class PrijavaNaTrening
{
    public int Id { get; set; }

    public DateTime VremePrijave { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Prijavljen";

    [Required]
    public string ClanId { get; set; } = string.Empty;
    public User Clan { get; set; } = null!;

    public int TreningId { get; set; }
    public Trening Trening { get; set; } = null!;
}
