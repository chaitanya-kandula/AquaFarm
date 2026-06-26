using AquaFarmApi.Data;
using AquaFarmApi.DTOs;
using AquaFarmApi.Models;
using AquaFarmApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace AquaFarmApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class WaterQualityController : BaseController
    {
        private readonly MongoDbContext _db;
        private readonly NotificationService _notify;
        private readonly EmailService _email;
        public WaterQualityController(MongoDbContext db, NotificationService notify, EmailService email)
        { _db = db; _notify = notify; _email = email; }
 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var records = await _db.WaterQualities.Find(w => w.UserId == queryId).ToListAsync();
            return Ok(records.OrderByDescending(w => w.RecordedAt));
        }
 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WaterQualityDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var record = new WaterQuality {
                PondId = dto.pondId, Ph = dto.ph, DissolvedOxygen = dto.dissolvedOxygen,
                Temperature = dto.temperature, Ammonia = dto.ammonia, UserId = uid
            };
            await _db.WaterQualities.InsertOneAsync(record);
            await CheckAndAlert(record, uid);
            return Ok(record);
        }
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.WaterQualities.DeleteOneAsync(x => x.Id == id && x.UserId == uid);
            if (r.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
 
        private async Task CheckAndAlert(WaterQuality r, string uid)
        {
            var issues = new List<string>();
            if (r.Ph < 6.0 || r.Ph > 9.0)          issues.Add($"pH {r.Ph}");
            if (r.DissolvedOxygen < 4.0)             issues.Add($"DO {r.DissolvedOxygen} mg/L");
            if (r.Ammonia > 1.0)                     issues.Add($"Ammonia {r.Ammonia} mg/L");
            if (r.Temperature > 35 || r.Temperature < 10) issues.Add($"Temp {r.Temperature}°C");
 
            if (!issues.Any()) return;
 
            await _notify.SendToUser(uid, "warning",
                "⚠️ Water Quality Alert", string.Join(", ", issues));
 
            var user = await _db.Users.Find(u => u.Id == uid).FirstOrDefaultAsync();
            var pond = await _db.Ponds.Find(p => p.Id == r.PondId).FirstOrDefaultAsync();
            if (user != null && pond != null)
                await _email.SendWaterQualityAlertAsync(
                    user.Email, user.FullName, pond.Name, issues);
        }
    }
}