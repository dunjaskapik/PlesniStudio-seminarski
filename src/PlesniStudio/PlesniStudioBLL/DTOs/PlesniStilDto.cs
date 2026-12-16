
namespace PlesniStudioBLL.DTOs;

    public class PlesniStilDto
    {
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public bool Aktivan { get; set; } = true;
    public int BrojGrupa { get; set; }
}
