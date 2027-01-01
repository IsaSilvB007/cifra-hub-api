namespace CifraHub.Api.DTOs.Dashboard;

public class MembroResumoDto
{
    public int UsuarioId { get; set; }
    public string UsuarioNome { get; set; } = string.Empty;
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal Total { get; set; }
    public int QuantidadeLancamentos { get; set; }
}
