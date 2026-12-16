using System.ComponentModel.DataAnnotations;

namespace PlesniStudioMVC.Models;

public class PrijavaViewModel
{
    public int Id { get; set; }

    public string? ClanId { get; set; }

    public string? ClanPrikaz { get; set; }

    public int TreningId { get; set; }

    [Required(ErrorMessage = "Izaberi grupu.")]
    public int GrupaId { get; set; }

    [Required(ErrorMessage = "Izaberi mesec.")]
    public string Mesec { get; set; } = DateTime.Today.ToString("yyyy-MM");

    public string? GrupaNaziv { get; set; }

    public DateTime DatumVremePocetka { get; set; }

    public string? Sala { get; set; }

    public DateTime VremePrijave { get; set; }

    public string? Status { get; set; }
}