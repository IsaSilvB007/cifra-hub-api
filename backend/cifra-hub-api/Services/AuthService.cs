using CifraHub.Api.Configuration;
using CifraHub.Api.Data;
using CifraHub.Api.DTOs.Auth;
using CifraHub.Api.DTOs.Usuario;
using CifraHub.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CifraHub.Api.Services;

public class AuthService(
    AppDbContext context,
    IPasswordHashService passwordHashService,
    ITokenService tokenService,
    IOptions<JwtSettings> jwtSettings) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public async Task<AuthResponseDto?> RegistrarAsync(RegisterRequestDto request)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();

        var emailJaExiste = await context.Usuarios
            .AnyAsync(u => u.Email == emailNormalizado);

        if (emailJaExiste)
        {
            return null;
        }

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Email = emailNormalizado,
            SenhaHash = passwordHashService.HashPassword(request.Senha),
            CriadoEm = DateTime.UtcNow
        };

        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        return CriarAuthResponse(usuario);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();

        var usuario = await context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == emailNormalizado);

        if (usuario is null || !passwordHashService.VerifyPassword(request.Senha, usuario.SenhaHash))
        {
            return null;
        }

        return CriarAuthResponse(usuario);
    }

    public async Task<UsuarioResponseDto?> ObterUsuarioPorIdAsync(int usuarioId)
    {
        var usuario = await context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == usuarioId);

        if (usuario is null)
        {
            return null;
        }

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            CriadoEm = usuario.CriadoEm
        };
    }

    private AuthResponseDto CriarAuthResponse(Usuario usuario)
    {
        var token = tokenService.GenerateToken(usuario.Id, usuario.Email, usuario.Nome);

        return new AuthResponseDto
        {
            Token = token,
            ExpiraEm = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            Usuario = new UsuarioResponseDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                CriadoEm = usuario.CriadoEm
            }
        };
    }
}
