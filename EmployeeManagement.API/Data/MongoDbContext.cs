using EmployeeManagement.API.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EmployeeManagement.API.Data
{
    public class MongoDbContext
    {
        public readonly IMongoDatabase Database;
        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            Database = client.GetDatabase(settings.Value.DatabaseName);
        }
    }
}
