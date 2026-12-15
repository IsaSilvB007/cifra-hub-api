using CifraHub.Api.DTOs.Dashboard;

namespace CifraHub.Api.Services;

public interface IDashboardService
{
    Task<DashboardResumoDto> ObterResumoMensalAsync(int? mes, int? ano);
}