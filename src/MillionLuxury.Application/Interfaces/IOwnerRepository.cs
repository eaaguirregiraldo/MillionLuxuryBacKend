using MillionLuxury.Domain.Entities;

namespace MillionLuxury.Application.Interfaces;

public interface IOwnerRepository
{
    Task<List<Owner>> GetOwnersAsync();
    Task<Owner?> GetOwnerByIdAsync(string id);
    Task<Owner> CreateOwnerAsync(Owner owner);
}
