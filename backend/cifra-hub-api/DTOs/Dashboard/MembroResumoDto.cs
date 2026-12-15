namespace CifraHub.Api.DTOs.Dashboard;

public class MembroResumoDto
{
    public int UsuarioId { get; set; }
    public string UsuarioNome { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public int QuantidadeLancamentos { get; set; }
}
