using System.ComponentModel.DataAnnotations;

namespace PlesniStudioMVC.Models;

public class PlesniStilViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Naziv plesnog stila je obavezan.")]
    [Display(Name = "Naziv")]
    public string Naziv { get; set; } = string.Empty;

    [Display(Name = "Opis")]
    public string? Opis { get; set; }

    [Display(Name = "Aktivan")]
    public bool Aktivan { get; set; } = true;

    public int BrojGrupa { get; set; }
}
