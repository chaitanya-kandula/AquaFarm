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
    public class PondsController : BaseController
    {
        private readonly MongoDbContext _db;
        public PondsController(MongoDbContext db) { _db = db; }
 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var queryId = await GetQueryUserId(_db);
            var ponds = await _db.Ponds.Find(p => p.UserId == queryId).ToListAsync();
            return Ok(ponds.OrderByDescending(p => p.CreatedAt));
        }
 
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PondDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var pond = new Pond { Name = dto.name, SizeInAcres = dto.sizeInAcres,
                Location = dto.location, Status = dto.status, UserId = GetUserId() };
            await _db.Ponds.InsertOneAsync(pond);
            return Ok(pond);
        }
 
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] PondDto dto)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var p = await _db.Ponds.Find(x => x.Id == id && x.UserId == uid).FirstOrDefaultAsync();
            if (p == null) return NotFound();
            p.Name = dto.name; p.SizeInAcres = dto.sizeInAcres;
            p.Location = dto.location; p.Status = dto.status;
            await _db.Ponds.ReplaceOneAsync(x => x.Id == id, p);
            return Ok(p);
        }
 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var block = BlockViewer(); if (block != null) return block;
            var uid = GetUserId();
            var r = await _db.Ponds.DeleteOneAsync(x => x.Id == id && x.UserId == uid);
            if (r.DeletedCount == 0) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}
