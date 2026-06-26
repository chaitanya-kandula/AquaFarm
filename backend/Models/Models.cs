using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AquaFarmApi.Models
{
    public static class ISTTime
    {
        public static DateTime Now()
        {
            var ist = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ist);
        }
    }

    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Viewer";
        public string? OtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }

        // Viewer: stores the linked Admin's UserId (so Viewer sees Admin's data)
        // Admin:  always empty ""
        public string LinkedAdminId { get; set; } = "";

        public DateTime CreatedAt { get; set; } = ISTTime.Now();
    }

    public class Pond
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string Name { get; set; } = "";
        public double SizeInAcres { get; set; }
        public string Location { get; set; } = "";
        public string Status { get; set; } = "Active";
        public string UserId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = ISTTime.Now();
    }

    public class FishStock
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string PondId { get; set; } = "";
        public string Species { get; set; } = "";
        public int Quantity { get; set; }
        public double AverageWeightGrams { get; set; }
        public DateTime StockedDate { get; set; }
        public string UserId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = ISTTime.Now();
    }

    public class WaterQuality
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string PondId { get; set; } = "";
        public double Ph { get; set; }
        public double DissolvedOxygen { get; set; }
        public double Temperature { get; set; }
        public double Ammonia { get; set; }
        public string UserId { get; set; } = "";
        public DateTime RecordedAt { get; set; } = ISTTime.Now();
    }

    public class FeedingSchedule
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string PondId { get; set; } = "";
        public string FeedType { get; set; } = "";
        public double QuantityKg { get; set; }
        public string FeedingTime { get; set; } = "";
        public string Frequency { get; set; } = "Daily";
        public string UserId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = ISTTime.Now();
    }

    public class DiseaseAlert
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string PondId { get; set; } = "";
        public string DiseaseName { get; set; } = "";
        public string Severity { get; set; } = "Low";
        public string Description { get; set; } = "";
        public bool Resolved { get; set; } = false;
        public string UserId { get; set; } = "";
        public DateTime ReportedAt { get; set; } = ISTTime.Now();
    }

    public class CatchRevenue
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string PondId { get; set; } = "";
        public DateTime CatchDate { get; set; }
        public double QuantityKg { get; set; }
        public double PricePerKg { get; set; }

        [BsonIgnore]
        public double TotalRevenue => QuantityKg * PricePerKg;

        [BsonIgnore]
        public string CatchDateStr
        {
            get => CatchDate.ToString("yyyy-MM-dd");
            set => CatchDate = DateTime.TryParse(value, out var d) ? d : DateTime.Now;
        }

        public string BuyerName { get; set; } = "";
        public string UserId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = ISTTime.Now();
    }

    public class GrowthFCR
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string PondId { get; set; } = "";
        public double AverageWeightGrams { get; set; }
        public double TotalFeedKg { get; set; }
        public double Fcr { get; set; }
        public double GrowthRatePercent { get; set; }
        public string UserId { get; set; } = "";
        public DateTime RecordedAt { get; set; } = ISTTime.Now();
    }
    public class ActivityLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public string UserId { get; set; } = "";
        public string Action { get; set; } = "";
        public string Entity { get; set; } = "";
        public string EntityId { get; set; } = "";
        public DateTime Timestamp { get; set; } = ISTTime.Now();
    }
}