using CifraHub.Api.DTOs.Despesa;
using CifraHub.Api.Enums;
using CifraHub.Api.Models;
using CifraHub.Api.Repositories;

namespace CifraHub.Api.Services;

public class DespesaService : IDespesaService
{
    private readonly IDespesaRepository _despesaRepository;
    private readonly ICurrentUserService _currentUserService;

    public DespesaService(
        IDespesaRepository despesaRepository,
        ICurrentUserService currentUserService)
    {
        _despesaRepository = despesaRepository;
        _currentUserService = currentUserService;
    }

    public async Task<List<DespesasResponseDto>> ListarPorCompetenciaAsync(int mes, int ano, TipoCategoria? tipo = null)
    {
        if (!_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        if (mes < 1 || mes > 12)
            throw new ArgumentException("O mês deve estar entre 1 e 12.");

        if (ano < 2000 || ano > 2100)
            throw new ArgumentException("O ano informado é inválido.");

        if (tipo.HasValue && !Enum.IsDefined(tipo.Value))
            throw new ArgumentException("Tipo de transação inválido. Use 1 (Receita) ou 2 (Despesa).");

        var usuarioId = _currentUserService.UsuarioId;
        var familiaId = await _despesaRepository.ObterFamiliaIdDoUsuarioAsync(usuarioId);

        var despesas = await _despesaRepository.ListarVisiveisPorCompetenciaAsync(usuarioId, familiaId, mes, ano, tipo);
        return despesas.Select(MapearParaDto).ToList();
    }

    public async Task<DespesasResponseDto> CriarAsync(CriarDespesaDto dto)
    {
        if (!_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        ValidarDto(dto);

        var categoriaExiste = await _despesaRepository.CategoriaExisteAsync(dto.CategoriaId);
        if (!categoriaExiste)
            throw new KeyNotFoundException("Categoria informada não foi encontrada.");

        var usuarioId = _currentUserService.UsuarioId;
        var familiaId = await _despesaRepository.ObterFamiliaIdDoUsuarioAsync(usuarioId);

        if (dto.Visibilidade == VisibilidadeDespesa.Compartilhado && familiaId is null)
            throw new InvalidOperationException("Usuário precisa pertencer a uma família para criar despesa compartilhada.");

        var despesa = new Despesa
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim(),
            Visibilidade = dto.Visibilidade,
            Recorrencia = dto.Recorrencia,
            Tipo = dto.Tipo,
            DataInicio = dto.DataInicio,
            DataFim = dto.Recorrencia == TipoRecorrencia.Pontual ? dto.DataInicio : dto.DataFim,
            FormaPagamento = dto.FormaPagamento,
            ContaId = dto.ContaId,
            CategoriaId = dto.CategoriaId,
            UserId = usuarioId,
            FamiliaId = dto.Visibilidade == VisibilidadeDespesa.Compartilhado ? familiaId : null,
            CriadoEm = DateTime.UtcNow
        };

        var criada = await _despesaRepository.AdicionarAsync(despesa);
        var carregada = await _despesaRepository.ObterPorIdAsync(criada.Id) ?? criada;

        return MapearParaDto(carregada);
    }

    public async Task RemoverAsync(int id)
    {
        if (!_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        var despesa = await _despesaRepository.ObterPorIdAsync(id);
        if (despesa is null)
            throw new KeyNotFoundException("Despesa não encontrada.");

        if (despesa.UserId != _currentUserService.UsuarioId)
            throw new UnauthorizedAccessException("Você não tem permissão para remover esta despesa.");

        await _despesaRepository.RemoverAsync(despesa);
    }

    private static void ValidarDto(CriarDespesaDto dto)
    {
        if (dto.Valor <= 0)
            throw new ArgumentException("O valor da despesa deve ser maior que zero.");

        if (!Enum.IsDefined(dto.Visibilidade))
            throw new ArgumentException("Visibilidade de despesa inválida.");

        if (!Enum.IsDefined(dto.Recorrencia))
            throw new ArgumentException("Tipo de recorrência inválido.");

        if (!Enum.IsDefined(dto.Tipo))
            throw new ArgumentException("Tipo de transação inválido. Use 1 (Receita) ou 2 (Despesa).");

        if (!Enum.IsDefined(dto.FormaPagamento))
            throw new ArgumentException("Forma de pagamento inválida.");

        if (dto.DataFim.HasValue && dto.DataFim.Value < dto.DataInicio)
            throw new ArgumentException("A data de fim não pode ser anterior à data de início.");
    }

    private static DespesasResponseDto MapearParaDto(Despesa despesa)
    {
        return new DespesasResponseDto
        {
            Id = despesa.Id,
            Descricao = despesa.Descricao,
            Valor = despesa.Valor,
            Observacao = despesa.Observacao,
            Visibilidade = despesa.Visibilidade,
            Recorrencia = despesa.Recorrencia,
            Tipo = despesa.Tipo,
            DataInicio = despesa.DataInicio,
            DataFim = despesa.DataFim,
            FormaPagamento = despesa.FormaPagamento,
            ContaId = despesa.ContaId,
            CategoriaId = despesa.CategoriaId,
            CategoriaNome = despesa.Categoria?.Nome,
            UserId = despesa.UserId,
            FamiliaId = despesa.FamiliaId,
            CriadoEm = despesa.CriadoEm
        };
    }
}