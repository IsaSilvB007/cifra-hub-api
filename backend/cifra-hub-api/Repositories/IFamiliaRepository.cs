using CifraHub.Api.Models;

namespace CifraHub.Api.Repositories;

public interface IFamiliaRepository
{
    Task<Usuario?> ObterUsuarioPorIdAsync(int usuarioId);
    Task<Familia?> ObterPorIdComMembrosAsync(int familiaId);
    Task<Familia?> ObterPorCodigoConviteComMembrosAsync(string codigoConvite);
    Task<bool> CodigoConviteExisteAsync(string codigoConvite);
    Task<Familia> CriarEVincularUsuarioAsync(Familia familia, Usuario usuario);
    Task SalvarAlteracoesAsync();
}
