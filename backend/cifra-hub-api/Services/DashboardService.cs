using CifraHub.Api.DTOs.Dashboard;
using CifraHub.Api.Enums;
using CifraHub.Api.Repositories;

namespace CifraHub.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly IDespesaRepository _despesaRepository;
    private readonly ICurrentUserService _currentUserService;

    public DashboardService(
        IDespesaRepository despesaRepository,
        ICurrentUserService currentUserService)
    {
        _despesaRepository = despesaRepository;
        _currentUserService = currentUserService;
    }

    public async Task<DashboardResumoDto> ObterResumoMensalAsync(int? mes, int? ano)
    {
        if (!_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        var agora = DateTime.UtcNow;
        var mesFinal = mes ?? agora.Month;
        var anoFinal = ano ?? agora.Year;

        if (mesFinal < 1 || mesFinal > 12)
            throw new ArgumentException("O mês deve estar entre 1 e 12.");

        if (anoFinal < 2000 || anoFinal > 2100)
            throw new ArgumentException("O ano informado é inválido.");

        var usuarioId = _currentUserService.UsuarioId;
        var familiaId = await _despesaRepository.ObterFamiliaIdDoUsuarioAsync(usuarioId);

        var despesas = await _despesaRepository.ListarVisiveisPorCompetenciaAsync(
            usuarioId,
            familiaId,
            mesFinal,
            anoFinal);

        var porCategoria = despesas
            .GroupBy(d => new { d.CategoriaId, d.Tipo })
            .Select(grupo => new CategoriaResumoDto
            {
                CategoriaId = grupo.Key.CategoriaId,
                CategoriaNome = grupo.First().Categoria?.Nome ?? "Sem categoria",
                Tipo = grupo.Key.Tipo,
                Total = grupo.Sum(d => d.Valor),
                QuantidadeLancamentos = grupo.Count()
            })
            .OrderByDescending(c => c.Total)
            .ThenBy(c => c.CategoriaNome)
            .ToList();

        var porMembro = despesas
            .GroupBy(d => d.UserId)
            .Select(grupo =>
            {
                var totalReceitasMembro = grupo
                    .Where(d => d.Tipo == TipoCategoria.Receita)
                    .Sum(d => d.Valor);
                var totalDespesasMembro = grupo
                    .Where(d => d.Tipo == TipoCategoria.Despesa)
                    .Sum(d => d.Valor);

                return new MembroResumoDto
                {
                    UsuarioId = grupo.Key,
                    UsuarioNome = grupo.First().Usuario?.Nome ?? "Usuário desconhecido",
                    TotalReceitas = totalReceitasMembro,
                    TotalDespesas = totalDespesasMembro,
                    Total = totalDespesasMembro,
                    QuantidadeLancamentos = grupo.Count()
                };
            })
            .OrderByDescending(m => m.TotalDespesas)
            .ThenBy(m => m.UsuarioNome)
            .ToList();

        var totalReceitas = despesas
            .Where(d => d.Tipo == TipoCategoria.Receita)
            .Sum(d => d.Valor);
        var totalDespesas = despesas
            .Where(d => d.Tipo == TipoCategoria.Despesa)
            .Sum(d => d.Valor);

        return new DashboardResumoDto
        {
            Ano = anoFinal,
            Mes = mesFinal,
            TotalReceitas = totalReceitas,
            TotalDespesas = totalDespesas,
            Saldo = totalReceitas - totalDespesas,
            TotalGasto = totalDespesas,
            PorCategoria = porCategoria,
            PorMembro = porMembro
        };
    }
}