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
    public class GrowthFcrController : BaseController
    {
        private readonly MongoDbContext _db;
        public GrowthFcrController(MongoDbContext db) { _db = db; }
 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var records = await _db.GrowthFCRs.Find(g => g.UserId == queryId).ToListAsync();
            return Ok(records.OrderByDescending(g => g.RecordedAt));
        }
 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GrowthFCRDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var record = new GrowthFCR {
                PondId = dto.pondId, AverageWeightGrams = dto.averageWeightGrams,
                TotalFeedKg = dto.totalFeedKg, Fcr = dto.fcr,
                GrowthRatePercent = dto.growthRatePercent, UserId = GetUserId()
            };
            await _db.GrowthFCRs.InsertOneAsync(record);
            return Ok(record);
        }
 
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] GrowthFCRDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var g = await _db.GrowthFCRs.Find(x => x.Id == id && x.UserId == uid).FirstOrDefaultAsync();
            if (g == null) return NotFound();
            g.PondId = dto.pondId; g.AverageWeightGrams = dto.averageWeightGrams;
            g.TotalFeedKg = dto.totalFeedKg; g.Fcr = dto.fcr;
            g.GrowthRatePercent = dto.growthRatePercent;
            await _db.GrowthFCRs.ReplaceOneAsync(x => x.Id == id, g);
            return Ok(g);
        }
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.GrowthFCRs.DeleteOneAsync(x => x.Id == id && x.UserId == uid);
            if (r.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}