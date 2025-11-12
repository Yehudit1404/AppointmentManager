using AppointmentManager.Configurations;
using AppointmentManager.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AppointmentManager.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;
        private readonly MongoDBSettings _settings;

        public MongoDbContext(IOptions<MongoDBSettings> settings)
        {
            _settings = settings.Value;
            var client = new MongoClient(_settings.ConnectionString);
            _database = client.GetDatabase(_settings.DatabaseName);
        }

        public IMongoCollection<Appointment> Appointments =>
            _database.GetCollection<Appointment>(_settings.AppointmentsCollectionName);
    }
}

