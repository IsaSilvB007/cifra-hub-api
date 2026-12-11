using System.Security.Cryptography;
using CifraHub.Api.DTOs.Familia;
using CifraHub.Api.DTOs.Usuario;
using CifraHub.Api.Models;
using CifraHub.Api.Repositories;

namespace CifraHub.Api.Services;

public class FamiliaService(IFamiliaRepository repository) : IFamiliaService
{
    private const string CaracteresCodigo = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task<FamiliaResponseDto?> ObterMinhaFamiliaAsync(int usuarioId)
    {
        var usuario = await repository.ObterUsuarioPorIdAsync(usuarioId);
        if (usuario?.FamiliaId is null)
        {
            return null;
        }

        var familia = await repository.ObterPorIdComMembrosAsync(usuario.FamiliaId.Value);
        return familia is null ? null : MapearParaResponse(familia);
    }

    public async Task<FamiliaResponseDto> CriarFamiliaAsync(CriarFamiliaRequestDto request, int usuarioId)
    {
        var usuario = await repository.ObterUsuarioPorIdAsync(usuarioId)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        if (usuario.FamiliaId.HasValue)
        {
            throw new InvalidOperationException("Usuário já pertence a uma família.");
        }

        var codigoConvite = await GerarCodigoConviteUnicoAsync();

        var familia = new Familia
        {
            Nome = request.Nome.Trim(),
            CodigoConvite = codigoConvite,
            CriadoEm = DateTime.UtcNow
        };

        var familiaCriada = await repository.CriarEVincularUsuarioAsync(familia, usuario);
        return MapearParaResponse(familiaCriada);
    }

    public async Task<FamiliaResponseDto?> EntrarNaFamiliaAsync(EntrarFamiliaRequestDto request, int usuarioId)
    {
        var usuario = await repository.ObterUsuarioPorIdAsync(usuarioId)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        if (usuario.FamiliaId.HasValue)
        {
            throw new InvalidOperationException("Usuário já pertence a uma família.");
        }

        var codigoNormalizado = request.CodigoConvite.Trim().ToUpperInvariant();
        var familia = await repository.ObterPorCodigoConviteComMembrosAsync(codigoNormalizado);

        if (familia is null)
        {
            return null;
        }

        usuario.FamiliaId = familia.Id;
        await repository.SalvarAlteracoesAsync();

        var familiaAtualizada = await repository.ObterPorIdComMembrosAsync(familia.Id);
        return familiaAtualizada is null ? null : MapearParaResponse(familiaAtualizada);
    }

    private async Task<string> GerarCodigoConviteUnicoAsync()
    {
        for (var tentativa = 0; tentativa < 10; tentativa++)
        {
            var codigo = RandomNumberGenerator.GetString(CaracteresCodigo, 8);
            if (!await repository.CodigoConviteExisteAsync(codigo))
            {
                return codigo;
            }
        }

        throw new InvalidOperationException("Não foi possível gerar um código de convite único.");
    }

    private static FamiliaResponseDto MapearParaResponse(Familia familia)
    {
        return new FamiliaResponseDto
        {
            Id = familia.Id,
            Nome = familia.Nome,
            CodigoConvite = familia.CodigoConvite,
            Membros = familia.Membros
                .OrderBy(m => m.Id)
                .Select(m => new UsuarioResponseDto
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    Email = m.Email,
                    CriadoEm = m.CriadoEm
                })
                .ToList()
        };
    }
}
