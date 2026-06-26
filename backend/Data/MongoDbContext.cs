using AquaFarmApi.Models;
using MongoDB.Driver;

namespace AquaFarmApi.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration config)
        {
            var connectionString = config["MongoDB:ConnectionString"];
            var databaseName = config["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<User> Users =>
            _database.GetCollection<User>("Users");

        public IMongoCollection<Pond> Ponds =>
            _database.GetCollection<Pond>("Ponds");

        public IMongoCollection<FishStock> FishStocks =>
            _database.GetCollection<FishStock>("FishStocks");

        public IMongoCollection<WaterQuality> WaterQualities =>
            _database.GetCollection<WaterQuality>("WaterQualities");

        public IMongoCollection<FeedingSchedule> FeedingSchedules =>
            _database.GetCollection<FeedingSchedule>("FeedingSchedules");

        public IMongoCollection<DiseaseAlert> DiseaseAlerts =>
            _database.GetCollection<DiseaseAlert>("DiseaseAlerts");

        public IMongoCollection<CatchRevenue> CatchRevenues =>
            _database.GetCollection<CatchRevenue>("CatchRevenues");

        public IMongoCollection<GrowthFCR> GrowthFCRs =>
            _database.GetCollection<GrowthFCR>("GrowthFCRs");

        public IMongoCollection<ActivityLog> ActivityLogs =>
            _database.GetCollection<ActivityLog>("ActivityLogs");
    }
}