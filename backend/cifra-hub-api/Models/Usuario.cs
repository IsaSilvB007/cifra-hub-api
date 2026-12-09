namespace CifraHub.Api.Models;

public class Usuario
{
    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
    public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();

    public int Id { get; set; }
    public string Nome { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
    public string SenhaHash { get; set; } = String.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public int? FamiliaId {get; set;}
    public Familia? Familia {get; set;}
}