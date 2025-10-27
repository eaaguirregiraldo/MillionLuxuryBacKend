using MillionLuxury.Application.DTOs;
using MillionLuxury.Application.Interfaces;
using MillionLuxury.Infrastructure.Repositories;

namespace MillionLuxury.Infrastructure.Services;

public class OwnerService : IOwnerService
{
    private readonly IOwnerRepository _repository;

    public OwnerService(IOwnerRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OwnerDto>> GetOwnersAsync(CancellationToken cancellationToken = default)
    {
        var owners = await _repository.GetOwnersAsync();
        return owners.Select(o => new OwnerDto
        {
            Id = o.Id.ToString(),
            Name = o.Name,
            Address = o.Address,
            Photo = o.Photo,
            Birthday = o.Birthday,
            CreatedAt = o.CreatedAt
        }).ToList();
    }

    public async Task<OwnerDto?> GetOwnerByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var owner = await _repository.GetOwnerByIdAsync(id);
        if (owner == null)
            return null;

        return new OwnerDto
        {
            Id = owner.Id.ToString(),
            Name = owner.Name,
            Address = owner.Address,
            Photo = owner.Photo,
            Birthday = owner.Birthday,
            CreatedAt = owner.CreatedAt
        };
    }
}
