using Nutrigas.Api.DTOs;

namespace Nutrigas.Api.Interfaces;

public record ColaboradorServiceResult<T>(bool Success, int StatusCode, string? ErrorMessage, T? Data);

public interface IColaboradorService
{
    Task<ColaboradorServiceResult<ColaboradorResponseDto>> RegistrarAsync(RegistrarColaboradorRequestDto dto);

    Task<ColaboradorServiceResult<IReadOnlyList<ColaboradorResponseDto>>> ListarAsync(string? estado);

    Task<ColaboradorServiceResult<ColaboradorResponseDto>> HabilitarAsync(int id);

    Task<ColaboradorServiceResult<ColaboradorResponseDto>> DarDeBajaAsync(int id);
}
