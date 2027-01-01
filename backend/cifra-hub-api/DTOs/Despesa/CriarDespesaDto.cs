using System.ComponentModel.DataAnnotations;
using CifraHub.Api.Enums;

namespace CifraHub.Api.DTOs.Despesa;

public class CriarDespesaDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [StringLength(500)]
    public string? Observacao { get; set; }

    public VisibilidadeDespesa Visibilidade { get; set; } = VisibilidadeDespesa.Compartilhado;

    public TipoRecorrencia Recorrencia { get; set; } = TipoRecorrencia.Pontual;

    public TipoCategoria Tipo { get; set; } = TipoCategoria.Despesa;

    [Required]
    public DateOnly DataInicio { get; set; }

    public DateOnly? DataFim { get; set; }

    [Required]
    public FormaPagamento FormaPagamento { get; set; }

    public int? ContaId { get; set; }

    [Required]
    public int CategoriaId { get; set; }
}