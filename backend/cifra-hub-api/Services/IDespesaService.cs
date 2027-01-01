using CifraHub.Api.DTOs.Despesa;
using CifraHub.Api.Enums;

namespace CifraHub.Api.Services;

public interface IDespesaService
{
    Task<List<DespesasResponseDto>> ListarPorCompetenciaAsync(int mes, int ano, TipoCategoria? tipo = null);
    Task<DespesasResponseDto> CriarAsync(CriarDespesaDto dto);
    Task RemoverAsync(int id);
}