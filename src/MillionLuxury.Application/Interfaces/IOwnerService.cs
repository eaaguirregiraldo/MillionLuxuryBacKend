using MillionLuxury.Application.DTOs;

namespace MillionLuxury.Application.Interfaces;

public interface IOwnerService
{
    Task<List<OwnerDto>> GetOwnersAsync(CancellationToken cancellationToken = default);
    Task<OwnerDto?> GetOwnerByIdAsync(string id, CancellationToken cancellationToken = default);
}
