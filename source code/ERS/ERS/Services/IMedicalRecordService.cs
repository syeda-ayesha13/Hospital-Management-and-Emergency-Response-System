
using ERS.DTOs;

namespace ERS.Services;

public interface IMedicalRecordService
{
    Task<IReadOnlyList<MedicalRecordResponseDto>> GetAllAsync(
        CancellationToken ct = default);

    Task<MedicalRecordResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<MedicalRecordResponseDto> CreateAsync(
        CreateMedicalRecordDto dto,
        CancellationToken ct = default);

    Task<bool> UpdateAsync(
        int id,
        UpdateMedicalRecordDto dto,
        CancellationToken ct = default);
}
