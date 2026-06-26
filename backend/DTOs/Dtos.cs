namespace AquaFarmApi.DTOs
{
    public class RegisterDto
    {
        public string fullName { get; set; } = "";
        public string email { get; set; } = "";
        public string password { get; set; } = "";
        public string role { get; set; } = "Viewer";

        // Required only when role == "Viewer"
        // Viewer enters the Admin's email to link to their farm data
        public string AdminEmail { get; set; } = "";
    }

    public class LoginDto
    {
        public string email { get; set; } = "";
        public string password { get; set; } = "";
    }

    public class OtpRequestDto
    {
        public string email { get; set; } = "";
    }

    public class VerifyOtpDto
    {
        public string email { get; set; } = "";
        public string otp { get; set; } = "";
    }

    public class ForgotPasswordDto
    {
        public string email { get; set; } = "";
    }

    public class ResetPasswordDto
    {
        public string email { get; set; } = "";
        public string otp { get; set; } = "";
        public string newPassword { get; set; } = "";
    }

    public class UpdateProfileDto
    {
        public string fullName { get; set; } = "";
        public string email { get; set; } = "";
    }

    public class ChangePasswordDto
    {
        public string currentPassword { get; set; } = "";
        public string newPassword { get; set; } = "";
    }

    public class PondDto
    {
        public string name { get; set; } = "";
        public double sizeInAcres { get; set; }
        public string location { get; set; } = "";
        public string status { get; set; } = "Active";
    }

    public class FishStockDto
    {
        public string pondId { get; set; } = "";
        public string species { get; set; } = "";
        public int quantity { get; set; }
        public double averageWeightGrams { get; set; }
        public string stockedDate { get; set; } = "";
    }

    public class WaterQualityDto
    {
        public string pondId { get; set; } = "";
        public double ph { get; set; }
        public double dissolvedOxygen { get; set; }
        public double temperature { get; set; }
        public double ammonia { get; set; }
    }

    public class FeedingScheduleDto
    {
        public string pondId { get; set; } = "";
        public string feedType { get; set; } = "";
        public double quantityKg { get; set; }
        public string feedingTime { get; set; } = "";
        public string frequency { get; set; } = "Daily";
    }

    public class DiseaseAlertDto
    {
        public string pondId { get; set; } = "";
        public string diseaseName { get; set; } = "";
        public string severity { get; set; } = "Low";
        public string description { get; set; } = "";
    }

    public class CatchRevenueDto
    {
        public string pondId { get; set; } = "";
        public string catchDate { get; set; } = "";
        public double quantityKg { get; set; }
        public double pricePerKg { get; set; }
        public string buyerName { get; set; } = "";
    }

    public class GrowthFCRDto
    {
        public string pondId { get; set; } = "";
        public double averageWeightGrams { get; set; }
        public double totalFeedKg { get; set; }
        public double fcr { get; set; }
        public double growthRatePercent { get; set; }
    }
}