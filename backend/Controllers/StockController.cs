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
    public class StockController : BaseController
    {
        private readonly MongoDbContext _db;
        public StockController(MongoDbContext db) { _db = db; }
 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var stocks = await _db.FishStocks.Find(s => s.UserId == queryId).ToListAsync();
            return Ok(stocks.OrderByDescending(s => s.CreatedAt));
        }
 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FishStockDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var stock = new FishStock {
                PondId = dto.pondId, Species = dto.species, Quantity = dto.quantity,
                AverageWeightGrams = dto.averageWeightGrams,
                StockedDate = DateTime.TryParse(dto.stockedDate, out var d) ? d : DateTime.Now,
                UserId = GetUserId()
            };
            await _db.FishStocks.InsertOneAsync(stock);
            return Ok(stock);
        }
 
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] FishStockDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var s = await _db.FishStocks.Find(x => x.Id == id && x.UserId == uid).FirstOrDefaultAsync();
            if (s == null) return NotFound();
            s.PondId = dto.pondId; s.Species = dto.species; s.Quantity = dto.quantity;
            s.AverageWeightGrams = dto.averageWeightGrams;
            s.StockedDate = DateTime.TryParse(dto.stockedDate, out var d) ? d : s.StockedDate;
            await _db.FishStocks.ReplaceOneAsync(x => x.Id == id, s);
            return Ok(s);
        }
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.FishStocks.DeleteOneAsync(x => x.Id == id && x.UserId == uid);
            if (r.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}
