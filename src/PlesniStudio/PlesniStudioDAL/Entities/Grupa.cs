using System.ComponentModel.DataAnnotations;

namespace PlesniStudioDAL.Entities;

public class Grupa
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Naziv { get; set; } = string.Empty;

    [Range(1, 200)]
    public int MaxKapacitet { get; set; }

    [Range(0, 1000000)]
    public decimal MesecnaCena { get; set; }

    [MaxLength(500)]
    public string? Opis { get; set; }

    public bool Aktivna { get; set; }

    public int PlesniStilId { get; set; }
    public PlesniStil PlesniStil { get; set; } = null!;

    [Required]
    public string TrenerId { get; set; } = string.Empty;
    public User Trener { get; set; } = null!;

    public ICollection<Trening> Treninzi { get; set; } = new List<Trening>();
    public ICollection<Clanarina> Clanarine { get; set; } = new List<Clanarina>();
}