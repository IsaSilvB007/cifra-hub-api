using CifraHub.Api.DTOs.Despesa;

namespace CifraHub.Api.Services;

public interface IDespesaService
{
    Task<DespesasResponseDto> CriarAsync(CriarDespesaDto dto);
    Task RemoverAsync(int id);
}