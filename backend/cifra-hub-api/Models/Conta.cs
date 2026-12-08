using CifraHub.Api.Enums;

namespace CifraHub.Api.Models;

public class Conta
{
    public int Id { get; set; }
    public string Nome { get; set; } = String.Empty;
    public TipoConta Tipo { get; set; }
    public decimal SaldoInicial { get; set; }

    public int UserId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}