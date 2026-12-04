using System.ComponentModel.DataAnnotations;

namespace PlesniStudioDAL.Entities;

public class PlesniStil
{
    public  int Id { get; set; }

    [Required, MaxLength(100)]
    public string Naziv { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Opis { get; set; }

    public bool Aktivan { get; set; } = true;

    public ICollection<Grupa> Grupe { get; set; } = new List<Grupa>();
}
