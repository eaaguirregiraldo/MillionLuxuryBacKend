using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MillionLuxury.Domain.Entities;

public class Property
{
    [BsonId]
    public BsonObjectId Id { get; set; } = new BsonObjectId(ObjectId.GenerateNewId());
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = string.Empty;
    public int Year { get; set; }
    public BsonObjectId OwnerId { get; set; } = new BsonObjectId(ObjectId.GenerateNewId());
    public List<PropertyImage> Images { get; set; } = new();
    public List<PropertyTrace> Traces { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
