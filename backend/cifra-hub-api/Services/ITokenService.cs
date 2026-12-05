namespace CifraHub.Api.Services;

public interface ITokenService
{
    string GenerateToken(Guid usuarioId, Guid familiaId, string email, string nome);
}