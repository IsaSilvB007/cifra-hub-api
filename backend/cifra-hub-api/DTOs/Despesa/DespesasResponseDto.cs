using CifraHub.Api.Enums;

namespace CifraHub.Api.DTOs.Despesa;

public class DespesasResponseDto
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Observacao { get; set; }

    public VisibilidadeDespesa Visibilidade { get; set; }
    public TipoRecorrencia Recorrencia { get; set; }
    public TipoCategoria Tipo { get; set; }

    public DateOnly DataInicio { get; set; }
    public DateOnly? DataFim { get; set; }

    public FormaPagamento FormaPagamento { get; set; }

    public int? ContaId { get; set; }
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }

    public int UserId { get; set; }
    public int? FamiliaId { get; set; }

    public DateTime CriadoEm { get; set; }
}