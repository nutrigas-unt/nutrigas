using Nutrigas.Api.DTOs;

namespace Nutrigas.Api.Interfaces;

public record PlanillaServiceResult<T>(bool Success, int StatusCode, string? ErrorMessage, T? Data);

public interface IPlanillaService
{
    Task<IReadOnlyList<PlanillaResponseDto>> GetPlanillasAsync(
        int? filterColaboradorId,
        int? turnoId,
        DateOnly? desde,
        DateOnly? hasta);

    Task<PlanillaResponseDto?> GetPlanillaByIdAsync(int id);

    Task<PlanillaServiceResult<PlanillaResponseDto>> CreatePlanillaAsync(
        CreatePlanillaRequestDto dto,
        int authenticatedUserId,
        string authenticatedRole);

    Task<PlanillaServiceResult<PlanillaResponseDto>> UpdatePlanillaAsync(
        int id,
        UpdatePlanillaRequestDto dto);
}
