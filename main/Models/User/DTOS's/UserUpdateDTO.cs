using MongoDB.Bson.Serialization.Attributes;

namespace Api.Models.User.DTOS_s
{
    public class UserUpdateDTO
    {
        public string Id { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
      
        public string email { get; set; } = string.Empty;

        public string password { get; set; } = string.Empty;
        public int skin { get; set; } = 0;
   
        public string phoneNumber { get; set; } = string.Empty;

        public Permission permission { get; } = new Permission { aplication = "", level = Level.intern };

        public TypePortalAcess typePortalAcess { get; set; } = TypePortalAcess.User;
    }
}
