
using ERS.DTOs;

namespace ERS.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentResponseDto>> GetAllAsync(
        CancellationToken ct = default);

    Task<AppointmentResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<AppointmentResponseDto> CreateAsync(
        CreateAppointmentDto dto,
        CancellationToken ct = default);

    Task<bool> UpdateAsync(
        int id,
        UpdateAppointmentDto dto,
        CancellationToken ct = default);

    Task<bool> CancelAsync(
        int id,
        CancellationToken ct = default);
}
