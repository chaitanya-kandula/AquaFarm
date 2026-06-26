using AquaFarmApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using AquaFarmApi.Data;
using AquaFarmApi.Models;
using AquaFarmApi.DTOs;

namespace AquaFarmApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class DiseaseController : BaseController
    {
        private readonly MongoDbContext _db;
        private readonly NotificationService _notify;
        private readonly EmailService _email;

        public DiseaseController(MongoDbContext db, NotificationService notify, EmailService email)
        {
            _db     = db;
            _notify = notify;
            _email  = email;
        }

        // GET — Viewer sees linked Admin's alerts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var alerts = await _db.DiseaseAlerts
                .Find(a => a.UserId == queryId)
                .ToListAsync();
            return Ok(alerts.OrderByDescending(a => a.ReportedAt));
        }

        // GET by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var queryId = await GetQueryUserId(_db);
            var alert = await _db.DiseaseAlerts
                .Find(a => a.Id == id && a.UserId == queryId)
                .FirstOrDefaultAsync();
            if (alert == null) return NotFound();
            return Ok(alert);
        }

        // POST — Viewers blocked (only Admin can log a new disease alert)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DiseaseAlertDto dto)
        {
            var block = BlockViewer();
            if (block != null) return block;

            var uid = GetUserId();
            var alert = new DiseaseAlert
            {
                PondId      = dto.pondId,
                DiseaseName = dto.diseaseName,
                Severity    = dto.severity,
                Description = dto.description,
                Resolved    = false,
                UserId      = uid,
                ReportedAt  = ISTTime.Now()
            };

            await _db.DiseaseAlerts.InsertOneAsync(alert);

            // Send SignalR + Email for High / Critical
            if (alert.Severity == "High" || alert.Severity == "Critical")
            {
                await _notify.SendToUser(uid, "danger",
                    "Disease Alert", $"{alert.Severity}: {alert.DiseaseName}");

                var pond = await _db.Ponds.Find(p => p.Id == alert.PondId).FirstOrDefaultAsync();
                var user = await _db.Users.Find(u => u.Id == uid).FirstOrDefaultAsync();
                if (pond != null && user != null)
                    await _email.SendDiseaseAlertAsync(
                        user.Email, user.FullName,
                        pond.Name, alert.DiseaseName, alert.Severity);
            }

            return Ok(alert);
        }

        // PUT /{id}/resolve — BOTH Admin AND Viewer can resolve alerts
        // This is the one action Viewers are specifically allowed to perform
        [HttpPut("{id}/resolve")]
        public async Task<IActionResult> Resolve(string id)
        {
            // Use GetQueryUserId so Viewer resolves alert on Admin's data
            var queryId = await GetQueryUserId(_db);

            var alert = await _db.DiseaseAlerts
                .Find(a => a.Id == id && a.UserId == queryId)
                .FirstOrDefaultAsync();

            if (alert == null) return NotFound();

            alert.Resolved = true;
            await _db.DiseaseAlerts.ReplaceOneAsync(a => a.Id == id, alert);

            // Notify resolution
            var uid = GetUserId();
            await _notify.SendToUser(uid, "success",
                "Disease Resolved", $"{alert.DiseaseName} marked as resolved.");

            return Ok(alert);
        }

        // PUT /{id} — Full edit, Admin only
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] DiseaseAlertDto dto)
        {
            var block = BlockViewer();
            if (block != null) return block;

            var uid = GetUserId();
            var alert = await _db.DiseaseAlerts
                .Find(a => a.Id == id && a.UserId == uid)
                .FirstOrDefaultAsync();
            if (alert == null) return NotFound();

            alert.PondId      = dto.pondId;
            alert.DiseaseName = dto.diseaseName;
            alert.Severity    = dto.severity;
            alert.Description = dto.description;

            await _db.DiseaseAlerts.ReplaceOneAsync(a => a.Id == id, alert);
            return Ok(alert);
        }

        // DELETE — Admin only
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer();
            if (block != null) return block;

            var uid = GetUserId();
            var result = await _db.DiseaseAlerts
                .DeleteOneAsync(a => a.Id == id && a.UserId == uid);
            if (result.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}