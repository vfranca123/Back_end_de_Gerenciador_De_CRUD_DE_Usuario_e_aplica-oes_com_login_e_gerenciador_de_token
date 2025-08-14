using Api.Config;
using Api.Models.User;
using Api.Models.User.DTOS_s;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;


namespace Api.Service.CRUDs
{
    public class UserCrudService
    {
        private readonly ConfigDb _configDb;

        public UserCrudService(ConfigDb configDb)
        {
            _configDb = configDb;
        }

        public async Task<User> CreateUser(User user)
        {
           
            if (user == null || _configDb == null)
            {
                Console.WriteLine("Error");
                return null;
            }
            try
            {
                var hashedPassword = new PasswordHasher<User>().HashPassword(user, user.password);
                user.password = hashedPassword;

                await _configDb._UserCollection.InsertOneAsync(user);
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inserir usuário: {ex.Message}");
                return null;
            }
        }
        
        public async Task DeleteUser(string id)
        {
            if (_configDb == null) Console.WriteLine("Data Base error.");

            await _configDb._UserCollection.DeleteOneAsync(user => user.Id == id);
        }

        public async Task<User> GetUserById(string id)
        {
            if (_configDb == null) {  
                Console.WriteLine("Data Base error.");
                return null;
            }
            User user = await _configDb._UserCollection.Find(c => c.Id == id).FirstOrDefaultAsync();
            return user;
        }

        public async Task<User> GetUserByEmail(string email)
        {
            if (_configDb == null)
            {
                Console.WriteLine("Data Base error.");
                return null;
            }
            User user = await _configDb._UserCollection.Find(c => c.email == email).FirstOrDefaultAsync();
            return user;
        }


        public async Task<List<User>> GetAllUsers()
        {
            if (_configDb == null) {  
                Console.WriteLine("Data Base error.");
                return null;
            }
            var users = await _configDb._UserCollection.Find(_ => true).ToListAsync();
            return users;
        }

        public async Task<string> UpdateUser(UserUpdateDTO userDto)
        {
            if (_configDb == null){
                Console.WriteLine("Data Base error.");
                return "error";
            }

            else { 
                User user = await GetUserById(userDto.Id);
                user.name = userDto.name;
                user.email = userDto.email;
                user.password= userDto.password;
                user.skin= userDto.skin;
                user.lastUpdate= DateTime.Now;
                user.phoneNumber = userDto.phoneNumber;
                user.permission = userDto.permission;
                user.typePortalAcess = userDto.typePortalAcess;

                await _configDb._UserCollection.ReplaceOneAsync(u => u.Id == userDto.Id, user);
                return "ok";
            }
        }


    }
}

