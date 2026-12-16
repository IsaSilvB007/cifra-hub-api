using CifraHub.Api.Data;
using CifraHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CifraHub.Api.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> ObterPorUsuarioAsync(int userId)
    {
        return await _context.Categorias
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Categoria?> ObterPorIdEUsuarioAsync(int id, int userId)
    {
        return await _context.Categorias
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
    }

    public async Task<Categoria> AdicionarAsync(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task AtualizarAsync(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> PossuiVinculosAsync(int categoriaId)
    {
        return await _context.Despesas.AnyAsync(d => d.CategoriaId == categoriaId)
            || await _context.Transacoes.AnyAsync(t => t.CategoriaId == categoriaId);
    }

    public async Task RemoverAsync(Categoria categoria)
    {
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
    }
}