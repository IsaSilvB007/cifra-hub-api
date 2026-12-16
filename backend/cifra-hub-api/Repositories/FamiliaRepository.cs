using CifraHub.Api.Data;
using CifraHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CifraHub.Api.Repositories;

public class FamiliaRepository(AppDbContext context) : IFamiliaRepository
{
    public async Task<Usuario?> ObterUsuarioPorIdAsync(int usuarioId)
    {
        return await context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == usuarioId);
    }

    public async Task<Familia?> ObterPorIdComMembrosAsync(int familiaId)
    {
        return await context.Familias
            .AsNoTracking()
            .Include(f => f.Membros)
            .FirstOrDefaultAsync(f => f.Id == familiaId);
    }

    public async Task<Familia?> ObterPorCodigoConviteComMembrosAsync(string codigoConvite)
    {
        return await context.Familias
            .Include(f => f.Membros)
            .FirstOrDefaultAsync(f => f.CodigoConvite == codigoConvite);
    }

    public async Task<bool> CodigoConviteExisteAsync(string codigoConvite)
    {
        return await context.Familias
            .AnyAsync(f => f.CodigoConvite == codigoConvite);
    }

    public async Task<Familia> CriarEVincularUsuarioAsync(Familia familia, Usuario usuario)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        context.Familias.Add(familia);
        await context.SaveChangesAsync();

        usuario.FamiliaId = familia.Id;
        await context.SaveChangesAsync();

        await transaction.CommitAsync();

        return await context.Familias
            .AsNoTracking()
            .Include(f => f.Membros)
            .FirstAsync(f => f.Id == familia.Id);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await context.SaveChangesAsync();
    }
}
