namespace CifraHub.Api.Services;

public interface ITokenService
{
    string GenerateToken(int usuarioId, string email, string nome);
}