using System.ComponentModel.DataAnnotations;

namespace PlesniStudioMVC.Models;

public class TreningViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Grupa je obavezna.")]
    [Display(Name = "Grupa")]
    public int GrupaId { get; set; }
    public string GrupaNaziv { get; set; } = string.Empty;
    public string PlesniStilNaziv { get; set; } = string.Empty;

    [Required(ErrorMessage = "Datum i vreme početka su obavezni.")]
    [Display(Name = "Datum i vreme početka")]
    public DateTime DatumVremePocetka { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(18);

    [Required(ErrorMessage = "Sala je obavezna.")]
    [Display(Name = "Sala")]
    public string Sala { get; set; } = "Sala 1";

    [Range(1, 500, ErrorMessage = "Maksimalan broj članova mora biti veći od 0.")]
    [Display(Name = "Maksimalan broj članova")]
    public int MaxBrojClanova { get; set; } = 15;
}
