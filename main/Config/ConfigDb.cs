using MongoDB.Driver;
using Api.Models.User;
using Api.Models.Application;

namespace Api.Config
{
    public class ConfigDb
    {
        private readonly IMongoDatabase _database;

        
        public IMongoCollection<User> _UserCollection { get; }
        public IMongoCollection<Application> _ApplicationCollection { get; }

        public ConfigDb()
        {
            var connectionString = "mongodb://localhost:27017";
            var client = new MongoClient(connectionString);

            //definição do banco de dados
            _database = client.GetDatabase("PortalLocal");

            //definição das coleções
            _UserCollection = _database.GetCollection<User>("Users");
            _ApplicationCollection =_database.GetCollection<Application>("Application") ;

    }
}
}