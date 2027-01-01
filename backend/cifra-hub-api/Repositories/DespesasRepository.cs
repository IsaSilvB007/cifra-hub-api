using CifraHub.Api.Data;
using CifraHub.Api.Enums;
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

    public async Task<List<Despesa>> ListarVisiveisPorCompetenciaAsync(int usuarioId, int? familiaId, int mes, int ano, TipoCategoria? tipo = null)
    {
        var inicioMes = new DateOnly(ano, mes, 1);
        var fimMes = inicioMes.AddMonths(1).AddDays(-1);

        var query = _context.Despesas
            .AsNoTracking()
            .Include(d => d.Categoria)
            .Include(d => d.Usuario)
            .Where(d =>
                d.UserId == usuarioId ||
                (familiaId.HasValue &&
                 d.FamiliaId == familiaId.Value &&
                 d.Visibilidade == VisibilidadeDespesa.Compartilhado));

        query = query.Where(d =>
            (d.Recorrencia == TipoRecorrencia.Pontual &&
             d.DataInicio >= inicioMes &&
             d.DataInicio <= fimMes) ||
            (d.Recorrencia == TipoRecorrencia.Mensal &&
             d.DataInicio <= fimMes &&
             (d.DataFim == null || d.DataFim >= inicioMes)) ||
            (d.Recorrencia == TipoRecorrencia.Anual &&
             d.DataInicio <= fimMes &&
             (d.DataFim == null || d.DataFim >= inicioMes) &&
             d.DataInicio.Month == mes));

        if (tipo.HasValue)
        {
            query = query.Where(d => d.Tipo == tipo.Value);
        }

        return await query
            .OrderBy(d => d.DataInicio)
            .ThenBy(d => d.Id)
            .ToListAsync();
    }

    public async Task RemoverAsync(Despesa despesa)
    {
        _context.Despesas.Remove(despesa);
        await _context.SaveChangesAsync();
    }
}