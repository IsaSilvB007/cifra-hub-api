using CifraHub.Api.Data;
using CifraHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CifraHub.Api.Repositories;

public class DespesaRepository : IDespesaRepository
{
    private readonly AppDbContext _context;

    public DespesaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Despesa> AdicionarAsync(Despesa despesa)
    {
        _context.Despesas.Add(despesa);
        await _context.SaveChangesAsync();
        return despesa;
    }

    public async Task<Despesa?> ObterPorIdAsync(int id)
    {
        return await _context.Despesas
            .Include(d => d.Categoria)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<bool> CategoriaExisteAsync(int categoriaId)
    {
        return await _context.Categorias.AnyAsync(c => c.Id == categoriaId);
    }

    public async Task<int?> ObterFamiliaIdDoUsuarioAsync(int usuarioId)
    {
        return await _context.Usuarios
            .Where(u => u.Id == usuarioId)
            .Select(u => u.FamiliaId)
            .FirstOrDefaultAsync();
    }

    public async Task RemoverAsync(Despesa despesa)
    {
        _context.Despesas.Remove(despesa);
        await _context.SaveChangesAsync();
    }
}