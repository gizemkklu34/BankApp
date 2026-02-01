using Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;


namespace Infrastructure.Persistence.Mongo
{
    public class MongoContext
    {
        private readonly IMongoDatabase _database;

        public MongoContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration["Mongo:ConnectionString"]);
            _database = client.GetDatabase(configuration["Mongo:Database"]);
        }

        public IMongoCollection<Account> Accounts =>
            _database.GetCollection<Account>("accounts");
    }
}
