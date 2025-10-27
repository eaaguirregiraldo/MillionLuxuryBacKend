using MongoDB.Bson;

namespace MillionLuxury.Domain.ValueObjects;

public class ObjectId
{
    public BsonObjectId Value { get; }

    public ObjectId()
    {
        Value = new BsonObjectId(MongoDB.Bson.ObjectId.GenerateNewId());
    }

    public ObjectId(string id)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out var objectId))
        {
            Value = new BsonObjectId(MongoDB.Bson.ObjectId.GenerateNewId());
        }
        else
        {
            Value = new BsonObjectId(objectId);
        }
    }

    public ObjectId(BsonObjectId id)
    {
        Value = id;
    }

    public override string ToString() => Value.ToString();

    public override bool Equals(object? obj)
    {
        if (obj is ObjectId other)
            return Value.Equals(other.Value);
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();
}
