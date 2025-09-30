using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace kandalaila.Models
{
    [BsonIgnoreExtraElements]
    public class Restaurant
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; }

        [Required]
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [BsonElement("cuisine")]
        public string Cuisine { get; set; } = string.Empty;

        [Required]
        [BsonElement("borough")]
        public string Borough { get; set; } = string.Empty;
    }
}