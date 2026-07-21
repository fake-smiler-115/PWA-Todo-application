using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models;

public class Todo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    public int id { get; set; }
    
    public String name { get; set; } = String.Empty ;
    public bool status { get; set; } = false;
    // [BsonElement("user_id")]
    public int userid { get; set; }
}