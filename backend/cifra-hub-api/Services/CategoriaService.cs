using CifraHub.Api.DTOs;
using CifraHub.Api.Models;
using CifraHub.Api.Repositories;

namespace CifraHub.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaResponseDto>> ListarAsync(int userId)
    {
        var categorias = await _repository.ObterPorUsuarioAsync(userId);
        return categorias.Select(MapearParaResponse).ToList();
    }

    public async Task<CategoriaResponseDto?> ObterPorIdAsync(int id, int userId)
    {
        var categoria = await _repository.ObterPorIdEUsuarioAsync(id, userId);
        return categoria is null ? null : MapearParaResponse(categoria);
    }

    public async Task<CategoriaResponseDto> CriarAsync(CriarCategoriaDto dto, int userId)
    {
        ValidarDados(dto.Nome, (int)dto.Tipo);

        var categoria = new Categoria
        {
            Nome = dto.Nome.Trim(),
            Tipo = dto.Tipo,
            UserId = userId
        };

        var criada = await _repository.AdicionarAsync(categoria);
        return MapearParaResponse(criada);
    }

    public async Task<CategoriaResponseDto?> AtualizarAsync(int id, AtualizarCategoriaDto dto, int userId)
    {
        ValidarDados(dto.Nome, (int)dto.Tipo);

        var categoria = await _repository.ObterPorIdEUsuarioAsync(id, userId);
        if (categoria is null)
            return null;

        categoria.Nome = dto.Nome.Trim();
        categoria.Tipo = dto.Tipo;

        await _repository.AtualizarAsync(categoria);
        return MapearParaResponse(categoria);
    }

    public async Task<bool> RemoverAsync(int id, int userId)
    {
        var categoria = await _repository.ObterPorIdEUsuarioAsync(id, userId);
        if (categoria is null)
            return false;

        if (await _repository.PossuiVinculosAsync(id))
            throw new InvalidOperationException("Não é possível excluir uma categoria que possui despesas ou transações vinculadas.");

        await _repository.RemoverAsync(categoria);
        return true;
    }

    private static void ValidarDados(string nome, int tipo)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da categoria é obrigatório.");

        if (!Enum.IsDefined(typeof(Enums.TipoCategoria), tipo))
            throw new ArgumentException("Tipo de categoria inválido. Use 1 (Receita) ou 2 (Despesa).");
    }

    private static CategoriaResponseDto MapearParaResponse(Categoria categoria)
    {
        return new CategoriaResponseDto(categoria.Id, categoria.Nome, categoria.Tipo);
    }
}