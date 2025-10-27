using MillionLuxury.Application.DTOs;

namespace MillionLuxury.Application.Interfaces;

public interface IPropertyService
{
    Task<PaginatedResultDto<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filter, CancellationToken cancellationToken = default);
    Task<PropertyDto?> GetPropertyByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<PropertyDto> CreatePropertyAsync(PropertyDto dto, CancellationToken cancellationToken = default);
    Task<PropertyDto?> UpdatePropertyAsync(string id, PropertyDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeletePropertyAsync(string id, CancellationToken cancellationToken = default);
}
