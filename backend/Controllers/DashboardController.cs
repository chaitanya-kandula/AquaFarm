using Microsoft.AspNetCore.Mvc;
using AquaFarmApi.Data;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;

namespace AquaFarmApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class DashboardController : BaseController
    {
        private readonly MongoDbContext _db;
        public DashboardController(MongoDbContext db) { _db = db; }
 
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // Viewer automatically gets Admin's data here
            var queryId = await GetQueryUserId(_db);
 
            var ponds   = await _db.Ponds.Find(p => p.UserId == queryId).ToListAsync();
            var stocks  = await _db.FishStocks.Find(s => s.UserId == queryId).ToListAsync();
            var catches = await _db.CatchRevenues.Find(c => c.UserId == queryId).ToListAsync();
            var alerts  = await _db.DiseaseAlerts.Find(a => a.UserId == queryId).ToListAsync();
            var growths = await _db.GrowthFCRs.Find(g => g.UserId == queryId).ToListAsync();
            var feedings = await _db.FeedingSchedules.Find(f => f.UserId == queryId).ToListAsync();
            var waterQ  = await _db.WaterQualities.Find(w => w.UserId == queryId).ToListAsync();
 
            var revenueByMonth = catches
                .GroupBy(c => c.CatchDate.ToString("MMM yyyy"))
                .Select(g => new { month = g.Key, revenue = g.Sum(c => c.TotalRevenue) })
                .OrderBy(x => x.month).ToList();
 
            var stockBySpecies = stocks
                .GroupBy(s => s.Species)
                .Select(g => new { species = g.Key, quantity = g.Sum(s => s.Quantity) })
                .ToList();
 
            var waterTrend = waterQ
                .OrderByDescending(w => w.RecordedAt).Take(6)
                .Select(w => new { date = w.RecordedAt.ToString("dd MMM"), ph = w.Ph,
                    dissolvedOxygen = w.DissolvedOxygen, temperature = w.Temperature })
                .ToList();
 
            var feedByPond = feedings
                .GroupBy(f => f.PondId)
                .Select(g => new {
                    pondId   = g.Key,
                    pondName = ponds.FirstOrDefault(p => p.Id == g.Key)?.Name ?? g.Key,
                    totalKg  = g.Sum(f => f.QuantityKg)
                }).ToList();
 
            return Ok(new {
                totalPonds    = ponds.Count,
                activePonds   = ponds.Count(p => p.Status == "Active"),
                totalStock    = stocks.Sum(s => s.Quantity),
                totalRevenue  = catches.Sum(c => c.TotalRevenue),
                pendingAlerts = alerts.Count(a => !a.Resolved),
                avgFCR        = growths.Any() ? Math.Round(growths.Average(g => g.Fcr), 2) : 0,
                revenueByMonth,
                stockBySpecies,
                waterTrend,
                feedByPond
            });
        }
    }
}
 