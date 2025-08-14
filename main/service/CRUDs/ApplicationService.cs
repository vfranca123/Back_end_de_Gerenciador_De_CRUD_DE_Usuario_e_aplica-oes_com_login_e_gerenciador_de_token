
using Api.Config;
using Api.Models.Application;
using Api.Models.Application.DTO_s;
using MongoDB.Driver;

namespace Api.service.CRUDs
{
    public class ApplicationService
    {
        private readonly ConfigDb _configDb;
        public ApplicationService(ConfigDb configDb)
        {
            _configDb = configDb;
        }
        public async Task<Application> CreateApplication(Application app)
        {

            if (app == null || _configDb == null)
            {
                Console.WriteLine("Error");
                return null;
            }
            try
            {
                
                await _configDb._ApplicationCollection.InsertOneAsync(app);
                return app;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inserir usuário: {ex.Message}");
                return null;
            }
        }

        public async Task DeleteApplication(string id)
        {
            if (_configDb == null) Console.WriteLine("Data Base error.");

            await _configDb._ApplicationCollection.DeleteOneAsync(user => user.Id == id);
        }

        public async Task<Application> GetApplicationById(string id)
        {
            if (_configDb == null)
            {
                Console.WriteLine("Data Base error.");
                return null;
            }
            Application app = await _configDb._ApplicationCollection.Find(c => c.Id == id).FirstOrDefaultAsync();
            return app;
        }

        public async Task<List<Application>> GetAllApplications()
        {
            if (_configDb == null)
            {
                Console.WriteLine("Data Base error.");
                return null;
            }
            var apps = await _configDb._ApplicationCollection.Find(_ => true).ToListAsync();
            return apps;
        }

        public async Task<string> UpdateApplication(ApplicationUpdateDTO appUpdate)
        {
            if (_configDb == null)
            {
                Console.WriteLine("Data Base error.");
                return "error";
            }

            else
            {
                Application app = await GetApplicationById(appUpdate.Id);
                app.Name = appUpdate.Name;
                app.Description = appUpdate.Description;
                app.Link = appUpdate.Link;
                app.LastUpdate = DateTime.Now;

                await _configDb._ApplicationCollection.ReplaceOneAsync(a => a.Id == appUpdate.Id, app);
                return "ok";
            }
        }
    }
}
