
namespace PlesniStudioBLL.DTOs;

public class PrijavaNaTreningDto
{
    public int Id { get; set; }
    public string ClanId { get; set; } = string.Empty;
    public string ClanPrikaz { get; set; } = string.Empty;
    public int TreningId { get; set; }
    public string GrupaNaziv { get; set; } = string.Empty;
    public DateTime DatumVremePocetka { get; set; }
    public string Sala { get; set; } = string.Empty;
    public DateTime VremePrijave { get; set; }
    public string Status { get; set; } = "Prijavljen";
}
