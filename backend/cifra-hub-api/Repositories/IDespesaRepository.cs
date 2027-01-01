using CifraHub.Api.Enums;
using CifraHub.Api.Models;

namespace CifraHub.Api.Repositories;

public interface IDespesaRepository
{
    Task<Despesa> AdicionarAsync(Despesa despesa);
    Task<Despesa?> ObterPorIdAsync(int id);
    Task<bool> CategoriaExisteAsync(int categoriaId);
    Task<int?> ObterFamiliaIdDoUsuarioAsync(int usuarioId);
    Task<List<Despesa>> ListarVisiveisPorCompetenciaAsync(int usuarioId, int? familiaId, int mes, int ano, TipoCategoria? tipo = null);
    Task RemoverAsync(Despesa despesa);
}