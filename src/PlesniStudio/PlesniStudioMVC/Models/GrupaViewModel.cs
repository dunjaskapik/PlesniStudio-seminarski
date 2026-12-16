using System.ComponentModel.DataAnnotations;

namespace PlesniStudioMVC.Models;

public class GrupaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Naziv grupe je obavezan.")]
    [Display(Name = "Naziv")]
    public string Naziv { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plesni stil je obavezan.")]
    [Display(Name = "Plesni stil")]
    public int PlesniStilId { get; set; }
    public string PlesniStilNaziv { get; set; } = string.Empty;
    [Display(Name = "Trener")]
    public string? TrenerId { get; set; }
    public string TrenerPrikaz { get; set; } = "-";

    [Range(1, 500, ErrorMessage = "Maksimalan kapacitet mora biti veći od 0.")]
    [Display(Name = "Maksimalan kapacitet")]
    public int MaxKapacitet { get; set; } = 20;

    [Range(1, 1000000, ErrorMessage = "Mesečna cena mora biti veća od 0.")]
    [Display(Name = "Mesečna cena")]
    public decimal MesecnaCena { get; set; }

    [Display(Name = "Opis")]
    public string? Opis { get; set; }

    [Display(Name = "Aktivna")]
    public bool Aktivna { get; set; } = true;
}
