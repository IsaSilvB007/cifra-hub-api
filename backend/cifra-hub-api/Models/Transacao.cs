using CifraHub.Api.Enums;

namespace CifraHub.Api.Models;

public class Transacao
{
    public int Id { get; set; }
    public string Descricao { get; set; } = String.Empty;
    public decimal Valor { get; set; }
    public string? Observacao { get; set; } // Usa-se string? porque é um recurso opcional!
    public DateTime Data { get; set; } = DateTime.UtcNow;
    public FormaPagamento FormaPagamento { get; set; }

    public int ContaId { get; set; }
    public Conta Conta { get; set; } = null!;

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public int UserId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}