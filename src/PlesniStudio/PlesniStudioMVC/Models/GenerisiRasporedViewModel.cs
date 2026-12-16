using System.ComponentModel.DataAnnotations;

namespace PlesniStudioMVC.Models;

public class GenerisiRasporedViewModel
{
    [Required(ErrorMessage = "Izaberi grupu.")]
    public int GrupaId { get; set; }

    [Required(ErrorMessage = "Unesi početni datum.")]
    [DataType(DataType.Date)]
    public DateTime DatumOd { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Unesi krajnji datum.")]
    [DataType(DataType.Date)]
    public DateTime DatumDo { get; set; }= DateTime.Today.AddMonths(1);

    [Required(ErrorMessage = "Unesi vreme početka.")]
    [DataType(DataType.Time)]
    public TimeSpan VremePocetka { get; set; } = new TimeSpan(18, 0, 0);

    public List<DayOfWeek> IzabraniDani { get; set; } = new();

    [Required(ErrorMessage = "Unesi salu.")]
    public string Sala { get; set; } = "Sala 1";

    [Range(1, 200, ErrorMessage = "Maksimalan broj članova mora biti veći od 0.")]
    public int MaxBrojClanova { get; set; } = 16;

}
