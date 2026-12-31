using CifraHub.Api.Enums;

namespace CifraHub.Api.Models;

public class Despesa
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string? Observacao { get; set; }

    public VisibilidadeDespesa Visibilidade { get; set; } = VisibilidadeDespesa.Compartilhado;
    public TipoRecorrencia Recorrencia { get; set; } = TipoRecorrencia.Pontual;
    public TipoCategoria Tipo { get; set; } = TipoCategoria.Despesa;

    public DateOnly DataInicio { get; set; }
    public DateOnly? DataFim { get; set; }

    public FormaPagamento FormaPagamento { get; set; }

    public int? ContaId { get; set; }
    public Conta? Conta { get; set; }

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public int UserId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public int? FamiliaId { get; set; }
    public Familia? Familia { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}