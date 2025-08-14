using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Api.Models.Application
{
    public class Application
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("Link")]
        public string Link { get; set; } = string.Empty;

        [BsonElement("CreateTime")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        [BsonElement("LastUpdate")]
        public DateTime LastUpdate { get; set; } = DateTime.Now;
    }
}
