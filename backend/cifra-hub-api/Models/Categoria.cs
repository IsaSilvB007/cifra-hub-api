using CifraHub.Api.Enums;

namespace CifraHub.Api.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoCategoria Tipo { get; set; }

    public int UserId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}