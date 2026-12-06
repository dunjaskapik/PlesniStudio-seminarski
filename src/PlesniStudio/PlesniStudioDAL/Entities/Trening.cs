using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace PlesniStudioDAL.Entities;

public class Trening
{
    public int Id { get; set; }

    public DateTime DatumVremePocetka { get; set; }

    [Range(15, 480)]
    public int TrajanjeMinuta { get; set; } = 60;

    [Required, MaxLength(60)]
    public string Sala { get; set; } = "Sala 1";

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Zakazan";

    [MaxLength(500)]
    public string? Napomena { get; set; }

   
    [Range(1, 200)]
    public int MaxBrojClanova { get; set; } = 20;

    public int GrupaId { get; set; }
    public Grupa Grupa { get; set; } = null!;

    public ICollection<PrijavaNaTrening> Prijave { get; set; } = new List<PrijavaNaTrening>();
}
