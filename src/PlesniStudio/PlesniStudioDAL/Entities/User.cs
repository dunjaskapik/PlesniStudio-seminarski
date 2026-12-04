using Microsoft.AspNetCore.Identity;

namespace PlesniStudioDAL.Entities;

public class User : IdentityUser
{
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public DateTime? DatumRodjenja  { get; set; }
    public bool Aktivan { get; set; } = true;
    public DateTime DatumRegistracije { get; set; } = DateTime.UtcNow;

    public ICollection<Grupa> VodjenjeGrupe { get; set; } = new List<Grupa>();
    public ICollection<PrijavaNaTrening> Prijave { get; set; } = new List<PrijavaNaTrening>();
    public ICollection<Clanarina> Clanarine { get; set; } = new List<Clanarina>();
}