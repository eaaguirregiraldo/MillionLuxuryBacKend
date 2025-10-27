using MillionLuxury.Application.DTOs;
using MillionLuxury.Application.Interfaces;
using MillionLuxury.Infrastructure.Repositories;
using MillionLuxury.Domain.Entities;

namespace MillionLuxury.Infrastructure.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _repository;

    public PropertyService(IPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginatedResultDto<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filter, CancellationToken cancellationToken = default)
    {
        var skip = (filter.Page - 1) * filter.PageSize;
        
        var properties = await _repository.GetPropertiesAsync(
            filter.Name,
            filter.Address,
            filter.MinPrice,
            filter.MaxPrice,
            skip,
            filter.PageSize
        );

        var total = await _repository.GetPropertiesCountAsync(
            filter.Name,
            filter.Address,
            filter.MinPrice,
            filter.MaxPrice
        );

        var items = properties.Select(p => new PropertyDto
        {
            Id = p.Id.ToString(),
            Name = p.Name,
            Address = p.Address,
            Price = p.Price,
            CodeInternal = p.CodeInternal,
            Year = p.Year,
            OwnerId = p.OwnerId.ToString(),
            Image = p.Images.FirstOrDefault(i => i.Enabled) is PropertyImage enabledImage
                ? new PropertyImageDto
                {
                    Id = enabledImage.Id.ToString(),
                    File = enabledImage.File,
                    Enabled = true
                }
                : null,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        }).ToList();

        return new PaginatedResultDto<PropertyDto>
        {
            Items = items,
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<PropertyDto?> GetPropertyByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var property = await _repository.GetPropertyByIdAsync(id);
        if (property == null)
            return null;

        return new PropertyDto
        {
            Id = property.Id.ToString(),
            Name = property.Name,
            Address = property.Address,
            Price = property.Price,
            CodeInternal = property.CodeInternal,
            Year = property.Year,
            OwnerId = property.OwnerId.ToString(),
            Image = property.Images.FirstOrDefault(i => i.Enabled) is PropertyImage enabledImage
                ? new PropertyImageDto
                {
                    Id = enabledImage.Id.ToString(),
                    File = enabledImage.File,
                    Enabled = true
                }
                : null,
            CreatedAt = property.CreatedAt,
            UpdatedAt = property.UpdatedAt
        };
    }

    public async Task<PropertyDto> CreatePropertyAsync(PropertyDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<PropertyDto?> UpdatePropertyAsync(string id, PropertyDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeletePropertyAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _repository.DeletePropertyAsync(id);
    }
}
