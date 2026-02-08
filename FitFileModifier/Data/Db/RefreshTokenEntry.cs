using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FitFileModifier.Data.Db;

public class RefreshTokenEntry
{
    [BsonId] // Marks this as the document's ID
    [BsonRepresentation(BsonType.ObjectId)] // Allows MongoDB to store it as ObjectId
    public string Id { get; set; }
    public string Username { get; set; } = "";
    public string Token { get; set; } = "";
    public DateTime ExpiryDate { get; set; }
}