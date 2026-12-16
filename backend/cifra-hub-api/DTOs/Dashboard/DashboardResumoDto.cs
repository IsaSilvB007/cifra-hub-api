namespace CifraHub.Api.DTOs.Dashboard;

public class DashboardResumoDto
{
    public int Ano {get; set;}
    public int Mes {get; set;}
    public decimal TotalGasto {get; set;}
    public List<CategoriaResumoDto> PorCategoria {get; set;} = [];
    public List<MembroResumoDto> PorMembro {get; set;} = [];
}