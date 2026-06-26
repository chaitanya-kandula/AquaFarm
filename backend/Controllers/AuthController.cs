using AquaFarmApi.Data;
using AquaFarmApi.DTOs;
using AquaFarmApi.Models;
using AquaFarmApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace AquaFarmApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseController
    {
        private readonly MongoDbContext _db;
        private readonly JwtHelper _jwt;
        private readonly EmailService _email;

        public AuthController(MongoDbContext db, JwtHelper jwt, EmailService email)
        {
            _db    = db;
            _jwt   = jwt;
            _email = email;
        }

        // ── REGISTER ──────────────────────────────────────────────────────────
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var exists = await _db.Users.Find(u => u.Email == dto.email).AnyAsync();
            if (exists)
                return BadRequest(new { message = "Email already exists" });

            string linkedAdminId = "";

            // Viewer must link to an existing Admin
            if (dto.role != "Admin")
            {
                if (string.IsNullOrWhiteSpace(dto.AdminEmail))
                    return BadRequest(new { message = "Admin email is required for Viewer registration." });

                var admin = await _db.Users
                    .Find(u => u.Email == dto.AdminEmail && u.Role == "Admin")
                    .FirstOrDefaultAsync();

                if (admin == null)
                    return BadRequest(new { message = "No Admin account found with that email." });

                linkedAdminId = admin.Id;
            }

            var user = new User
            {
                FullName      = dto.fullName,
                Email         = dto.email,
                PasswordHash  = BCrypt.Net.BCrypt.HashPassword(dto.password),
                Role          = dto.role == "Admin" ? "Admin" : "Viewer",
                LinkedAdminId = linkedAdminId,
                CreatedAt     = ISTTime.Now()
            };

            await _db.Users.InsertOneAsync(user);
            var token = _jwt.GenerateToken(user);

            return Ok(new
            {
                token,
                user = new { user.Id, user.FullName, user.Email, user.Role }
            });
        }

        // ── LOGIN ─────────────────────────────────────────────────────────────
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _db.Users.Find(u => u.Email == dto.email).FirstOrDefaultAsync();

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials" });

            var token = _jwt.GenerateToken(user);

            return Ok(new
            {
                token,
                user = new { user.Id, user.FullName, user.Email, user.Role }
            });
        }

        // ── SEND OTP (for OTP-based login) ───────────────────────────────────
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp(ForgotPasswordDto dto)
        {
            var user = await _db.Users.Find(u => u.Email == dto.email).FirstOrDefaultAsync();
            if (user == null)
                return NotFound(new { message = "Email not found" });

            var otp = Random.Shared.Next(100000, 999999).ToString();
            Console.WriteLine($"Generated OTP: {otp}");

            var update = Builders<User>.Update
                .Set(u => u.OtpCode,   otp)
                .Set(u => u.OtpExpiry, DateTime.UtcNow.AddMinutes(10));

            await _db.Users.UpdateOneAsync(u => u.Email == dto.email, update);
            await _email.SendOtpAsync(user.Email, otp);

            return Ok(new { message = "OTP sent" });
        }

        // ── VERIFY OTP LOGIN ──────────────────────────────────────────────────
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto dto)
        {
            var user = await _db.Users.Find(u => u.Email == dto.email).FirstOrDefaultAsync();

            Console.WriteLine($"Entered OTP: {dto.otp}");
            Console.WriteLine($"DB OTP: {user?.OtpCode}");

            if (user == null)
                return Unauthorized(new { message = "Invalid email" });

            if (user.OtpCode != dto.otp)
                return Unauthorized(new { message = "Invalid OTP" });

            if (user.OtpExpiry == null || user.OtpExpiry < DateTime.UtcNow)
                return Unauthorized(new { message = "OTP expired" });

            var clearOtp = Builders<User>.Update
                .Set(u => u.OtpCode,   (string?)null)
                .Set(u => u.OtpExpiry, (DateTime?)null);

            await _db.Users.UpdateOneAsync(u => u.Email == dto.email, clearOtp);

            var token = _jwt.GenerateToken(user);

            return Ok(new
            {
                token,
                user = new { user.Id, user.FullName, user.Email, user.Role }
            });
        }

        // ── FORGOT PASSWORD ───────────────────────────────────────────────────
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var user = await _db.Users.Find(u => u.Email == dto.email).FirstOrDefaultAsync();
            if (user == null)
                return NotFound(new { message = "Email not found" });

            var otp = Random.Shared.Next(100000, 999999).ToString();

            var update = Builders<User>.Update
                .Set(u => u.OtpCode,   otp)
                .Set(u => u.OtpExpiry, DateTime.UtcNow.AddMinutes(10));

            await _db.Users.UpdateOneAsync(u => u.Email == dto.email, update);
            await _email.SendOtpAsync(user.Email, otp);

            return Ok(new { message = "Reset OTP sent" });
        }

        // ── RESET PASSWORD ────────────────────────────────────────────────────
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var user = await _db.Users.Find(u => u.Email == dto.email).FirstOrDefaultAsync();
            if (user == null)
                return Unauthorized(new { message = "Invalid email" });

            if (user.OtpCode != dto.otp)
                return Unauthorized(new { message = "Invalid OTP" });

            if (user.OtpExpiry == null || user.OtpExpiry < DateTime.UtcNow)
                return Unauthorized(new { message = "OTP expired" });

            var update = Builders<User>.Update
                .Set(u => u.PasswordHash, BCrypt.Net.BCrypt.HashPassword(dto.newPassword))
                .Set(u => u.OtpCode,      (string?)null)
                .Set(u => u.OtpExpiry,    (DateTime?)null);

            await _db.Users.UpdateOneAsync(u => u.Email == dto.email, update);

            return Ok(new { message = "Password reset successful" });
        }

        // ── UPDATE PROFILE ────────────────────────────────────────────────────
        [HttpPut("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var uid  = GetUserId();
            var user = await _db.Users.Find(u => u.Id == uid).FirstOrDefaultAsync();
            if (user == null)
                return NotFound(new { message = "User not found" });

            var update = Builders<User>.Update
                .Set(u => u.FullName, dto.fullName)
                .Set(u => u.Email,    dto.email);

            await _db.Users.UpdateOneAsync(u => u.Id == uid, update);

            return Ok(new { user.Id, dto.fullName, dto.email, user.Role });
        }

        // ── CHANGE PASSWORD ───────────────────────────────────────────────────
        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var uid  = GetUserId();
            var user = await _db.Users.Find(u => u.Id == uid).FirstOrDefaultAsync();
            if (user == null)
                return NotFound(new { message = "User not found" });

            if (!BCrypt.Net.BCrypt.Verify(dto.currentPassword, user.PasswordHash))
                return BadRequest(new { message = "Current password is incorrect" });

            var update = Builders<User>.Update
                .Set(u => u.PasswordHash, BCrypt.Net.BCrypt.HashPassword(dto.newPassword));

            await _db.Users.UpdateOneAsync(u => u.Id == uid, update);

            return Ok(new { message = "Password changed successfully" });
        }
    }
}