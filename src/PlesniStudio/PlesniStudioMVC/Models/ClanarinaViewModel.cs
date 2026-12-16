using System.ComponentModel.DataAnnotations;

namespace PlesniStudioMVC.Models;

public class ClanarinaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Član je obavezan.")]
    public string ClanId { get; set; } = string.Empty;
    public string ClanPrikaz { get; set; }=string.Empty;

    [Required(ErrorMessage = "Grupa je obavezna.")]
    public int GrupaId { get; set; }
    public string GrupaNaziv { get; set; } = string.Empty;
    public string PlesniStilNaziv { get; set; } = string.Empty;

    [Display(Name = "Datum od")]
    public DateTime DatumOd { get; set; } = DateTime.Today;

    [Display(Name = "Datum do")]
    public DateTime DatumDo { get; set; } = DateTime.Today.AddMonths(1);

    [Range(0, 1000000, ErrorMessage = "Iznos mora biti između 0 i 1.000.000.")]
    [Display(Name = "Iznos")]
    public decimal Iznos { get; set; }

    [Display(Name = "Plaćeno")]
    public bool Placeno { get; set; }
    public DateTime? DatumUplate { get; set; }


}
