namespace CifraHub.Api.Models;

public class Familia
{
    public ICollection<Usuario> Membros {get; set;} = new List<Usuario>();

    public int Id {get; set;}
    public string Nome {get; set;} = string.Empty;
    public string CodigoConvite {get; set;} = string.Empty;
    public DateTime CriadoEm {get; set;} = DateTime.UtcNow;
}