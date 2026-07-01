using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models;

public class Todo
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public String id { get; set; } = String.Empty;
    public String name { get; set; } = String.Empty ;
    public bool status { get; set; } = false;
    [BsonElement("user_id")]
    public int userid { get; set; }
}