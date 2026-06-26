using AquaFarmApi.Data;
using AquaFarmApi.DTOs;
using AquaFarmApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace AquaFarmApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class FeedingController : BaseController
    {
        private readonly MongoDbContext _db;
        public FeedingController(MongoDbContext db) { _db = db; }
 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var schedules = await _db.FeedingSchedules.Find(f => f.UserId == queryId).ToListAsync();
            return Ok(schedules.OrderByDescending(f => f.CreatedAt));
        }
 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FeedingScheduleDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var schedule = new FeedingSchedule {
                PondId = dto.pondId, FeedType = dto.feedType, QuantityKg = dto.quantityKg,
                FeedingTime = dto.feedingTime, Frequency = dto.frequency, UserId = GetUserId()
            };
            await _db.FeedingSchedules.InsertOneAsync(schedule);
            return Ok(schedule);
        }
 
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] FeedingScheduleDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var s = await _db.FeedingSchedules.Find(x => x.Id == id && x.UserId == uid).FirstOrDefaultAsync();
            if (s == null) return NotFound();
            s.PondId = dto.pondId; s.FeedType = dto.feedType; s.QuantityKg = dto.quantityKg;
            s.FeedingTime = dto.feedingTime; s.Frequency = dto.frequency;
            await _db.FeedingSchedules.ReplaceOneAsync(x => x.Id == id, s);
            return Ok(s);
        }
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.FeedingSchedules.DeleteOneAsync(x => x.Id == id && x.UserId == uid);
            if (r.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}