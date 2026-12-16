
using PlesniStudioDAL.Entities;

namespace PlesniStudioBLL.DTOs;

public class TreningDto
{
    public int Id { get; set; }
    public int GrupaId { get; set; }
    public string GrupaNaziv { get; set; } = string.Empty;
    public string PlesniStilNaziv { get; set; } = string.Empty;
    public DateTime DatumVremePocetka { get; set; }
    public string Sala { get; set; } = string.Empty;
    public int MaxBrojClanova { get; set; }
    public int BrojPrijavljenih { get; set; }
    public List<PrijavaNaTreningDto>Prijave { get; set; } = new();

}
