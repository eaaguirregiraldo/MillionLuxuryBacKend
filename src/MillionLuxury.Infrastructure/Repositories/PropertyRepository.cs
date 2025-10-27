using MongoDB.Driver;
using MongoDB.Bson;
using MillionLuxury.Domain.Entities;
using MillionLuxury.Infrastructure.Data;
using MillionLuxury.Application.Interfaces;

namespace MillionLuxury.Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IMongoCollection<Property> _collection;

    public PropertyRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<Property>("Properties");
    }

    public async Task<List<Property>> GetPropertiesAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice, int skip, int take)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();

        if (!string.IsNullOrEmpty(name))
            filters.Add(filterBuilder.Regex(p => p.Name, new BsonRegularExpression(name, "i")));

        if (!string.IsNullOrEmpty(address))
            filters.Add(filterBuilder.Regex(p => p.Address, new BsonRegularExpression(address, "i")));

        if (minPrice.HasValue)
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));

        if (maxPrice.HasValue)
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));

        var filter = filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;

        return await _collection
            .Find(filter)
            .SortByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Limit(take)
            .ToListAsync();
    }

    public async Task<int> GetPropertiesCountAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();

        if (!string.IsNullOrEmpty(name))
            filters.Add(filterBuilder.Regex(p => p.Name, new BsonRegularExpression(name, "i")));

        if (!string.IsNullOrEmpty(address))
            filters.Add(filterBuilder.Regex(p => p.Address, new BsonRegularExpression(address, "i")));

        if (minPrice.HasValue)
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));

        if (maxPrice.HasValue)
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));

        var filter = filters.Count > 0 ? filterBuilder.And(filters) : filterBuilder.Empty;

        return (int)await _collection.CountDocumentsAsync(filter);
    }

    public async Task<Property?> GetPropertyByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return null;
        
        var bsonId = new BsonObjectId(objectId);
        return await _collection.Find(p => p.Id == bsonId).FirstOrDefaultAsync();
    }

    public async Task<Property> CreatePropertyAsync(Property property)
    {
        await _collection.InsertOneAsync(property);
        return property;
    }

    public async Task<bool> UpdatePropertyAsync(string id, Property property)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return false;
        
        var bsonId = new BsonObjectId(objectId);
        var result = await _collection.ReplaceOneAsync(p => p.Id == bsonId, property);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeletePropertyAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return false;
        
        var bsonId = new BsonObjectId(objectId);
        var result = await _collection.DeleteOneAsync(p => p.Id == bsonId);
        return result.DeletedCount > 0;
    }
}
