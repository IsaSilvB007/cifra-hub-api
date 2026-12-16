using CifraHub.Api.Models;

namespace CifraHub.Api.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ObterPorUsuarioAsync(int userId);
    Task<Categoria?> ObterPorIdEUsuarioAsync(int id, int userId);
    Task<Categoria> AdicionarAsync(Categoria categoria);
    Task AtualizarAsync(Categoria categoria);
    Task<bool> PossuiVinculosAsync(int categoriaId);
    Task RemoverAsync(Categoria categoria);
}