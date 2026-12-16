
namespace PlesniStudioBLL.DTOs;

public class ClanarinaDto
{
    public int Id { get; set; }
    public string ClanId { get; set; } = string.Empty;
    public string ClanPrikaz { get; set; } = string.Empty;
    public int GrupaId { get; set; }
    public string GrupaNaziv { get; set; } = string.Empty;
    public string PlesniStilNaziv { get; set; } = string.Empty;
    public DateTime DatumOd { get; set; }
    public DateTime DatumDo { get; set; }
    public decimal Iznos { get; set; }
    public bool Placeno { get; set; }
    public DateTime? DatumUplate { get; set; }

}
