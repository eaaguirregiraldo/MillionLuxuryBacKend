using MongoDB.Driver;
using MongoDB.Bson;
using MillionLuxury.Domain.Entities;
using MillionLuxury.Infrastructure.Data;
using MillionLuxury.Application.Interfaces;

namespace MillionLuxury.Infrastructure.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly IMongoCollection<Owner> _collection;

    public OwnerRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<Owner>("Owners");
    }

    public async Task<List<Owner>> GetOwnersAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<Owner?> GetOwnerByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return null;
        
        var bsonId = new BsonObjectId(objectId);
        return await _collection.Find(o => o.Id == bsonId).FirstOrDefaultAsync();
    }

    public async Task<Owner> CreateOwnerAsync(Owner owner)
    {
        await _collection.InsertOneAsync(owner);
        return owner;
    }
}
