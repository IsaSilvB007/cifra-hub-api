using CifraHub.Api.Enums;

namespace CifraHub.Api.DTOs.Dashboard;

public class CategoriaResumoDto
{
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
    public TipoCategoria Tipo { get; set; }
    public decimal Total { get; set; }
    public int QuantidadeLancamentos { get; set; }
}