using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MillionLuxury.Domain.Entities;

public class PropertyTrace
{
    [BsonId]
    public BsonObjectId Id { get; set; } = new BsonObjectId(ObjectId.GenerateNewId());
    public DateTime DateSale { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public BsonObjectId PropertyId { get; set; } = new BsonObjectId(ObjectId.GenerateNewId());
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
