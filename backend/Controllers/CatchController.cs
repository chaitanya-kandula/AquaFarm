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
    public class CatchRevenueController : BaseController
    {
        private readonly MongoDbContext _db;
        public CatchRevenueController(MongoDbContext db) { _db = db; }
 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var catches = await _db.CatchRevenues.Find(c => c.UserId == queryId).ToListAsync();
            return Ok(catches.OrderByDescending(c => c.CatchDate));
        }
 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatchRevenueDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var record = new CatchRevenue {
                PondId = dto.pondId, QuantityKg = dto.quantityKg, PricePerKg = dto.pricePerKg,
                BuyerName = dto.buyerName, UserId = GetUserId(),
                CatchDate = DateTime.TryParse(dto.catchDate, out var d) ? d : DateTime.Now
            };
            await _db.CatchRevenues.InsertOneAsync(record);
            return Ok(record);
        }
 
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CatchRevenueDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.CatchRevenues.Find(x => x.Id == id && x.UserId == uid).FirstOrDefaultAsync();
            if (r == null) return NotFound();
            r.PondId = dto.pondId; r.QuantityKg = dto.quantityKg; r.PricePerKg = dto.pricePerKg;
            r.BuyerName = dto.buyerName;
            r.CatchDate = DateTime.TryParse(dto.catchDate, out var d) ? d : r.CatchDate;
            await _db.CatchRevenues.ReplaceOneAsync(x => x.Id == id, r);
            return Ok(r);
        }
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.CatchRevenues.DeleteOneAsync(x => x.Id == id && x.UserId == uid);
            if (r.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}