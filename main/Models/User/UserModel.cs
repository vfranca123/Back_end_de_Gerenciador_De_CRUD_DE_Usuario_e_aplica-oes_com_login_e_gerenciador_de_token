
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Api.Models.User
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("URI")]
        public string URI { get; set; } = "43000/0";
        
        [BsonElement("name")]
        public string name { get; set; } = string.Empty;

        [BsonElement("email")]
        public string email { get; set; } = string.Empty;

        [BsonElement("password")]
        public string password { get; set; } = string.Empty;

        [BsonElement("skin")]
        public int skin { get; set; } = 0;

        [BsonElement("createTime")]
        public DateTime createTime { get; set; } = DateTime.Now;

        [BsonElement("lastUpdate")]
        public DateTime lastUpdate { get; set; } = DateTime.Now;

        [BsonElement("phoneNumber")]
        public string phoneNumber { get; set; } = string.Empty;

        [BsonElement("permission")]
        public Permission permission { get; set; } = new Permission();

        [BsonElement("typePortalAcess")]
        public TypePortalAcess typePortalAcess { get; set; } = TypePortalAcess.User;


    }
}
