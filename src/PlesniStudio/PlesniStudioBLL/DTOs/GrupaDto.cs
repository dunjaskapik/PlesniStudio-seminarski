
namespace PlesniStudioBLL.DTOs;

public class GrupaDto
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public int PlesniStilId { get; set; }
    public string PlesniStilNaziv { get; set; } = string.Empty;
    public string? TrenerId { get; set; }
    public string TrenerPrikaz { get; set; } = "-";
    public decimal MesecnaCena { get; set; }
    public int MaxKapacitet { get; set; } = 20;
    public string? Opis { get; set; }
    public bool Aktivna { get; set; } = true;
}
