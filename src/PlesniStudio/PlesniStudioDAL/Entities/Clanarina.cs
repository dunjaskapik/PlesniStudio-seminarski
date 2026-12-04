using System.ComponentModel.DataAnnotations;

namespace PlesniStudioDAL.Entities;

public class Clanarina
{ 
    public int Id { get; set; }

    public DateTime DatumOd { get; set; }
    public DateTime DatumDo { get; set; }

    [Range(0, 1000000)]
    public decimal Iznos { get; set; }

    public bool Placeno { get; set; }
    public DateTime? DatumUplate { get; set; }

    [Required]
    public string ClanId { get; set; } = string.Empty;
    public User Clan { get; set; } = null!;

    public int GrupaId { get; set; }
    public Grupa Grupa { get; set; } = null!;
}
