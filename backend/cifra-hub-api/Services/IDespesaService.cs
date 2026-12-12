using CifraHub.Api.DTOs.Despesa;

namespace CifraHub.Api.Services;

public interface IDespesaService
{
    Task<List<DespesasResponseDto>> ListarPorCompetenciaAsync(int mes, int ano);
    Task<DespesasResponseDto> CriarAsync(CriarDespesaDto dto);
    Task RemoverAsync(int id);
}