using MillionLuxury.Domain.Entities;

namespace MillionLuxury.Application.Interfaces;

public interface IPropertyRepository
{
    Task<List<Property>> GetPropertiesAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice, int skip, int take);
    Task<int> GetPropertiesCountAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
    Task<Property?> GetPropertyByIdAsync(string id);
    Task<Property> CreatePropertyAsync(Property property);
    Task<bool> UpdatePropertyAsync(string id, Property property);
    Task<bool> DeletePropertyAsync(string id);
}
