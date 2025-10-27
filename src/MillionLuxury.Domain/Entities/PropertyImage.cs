using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MillionLuxury.Domain.Entities;

public class PropertyImage
{
    [BsonId]
    public BsonObjectId Id { get; set; } = new BsonObjectId(ObjectId.GenerateNewId());
    public BsonObjectId PropertyId { get; set; } = new BsonObjectId(ObjectId.GenerateNewId());
    public string File { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
