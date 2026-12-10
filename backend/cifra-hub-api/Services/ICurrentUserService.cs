namespace CifraHub.Api.Services;

public interface ICurrentUserService
{
    int UsuarioId { get; }
    string Email { get; }
    string Nome { get; }
    bool IsAuthenticated { get; }
}

