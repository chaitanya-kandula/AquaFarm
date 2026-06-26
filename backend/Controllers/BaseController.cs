using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AquaFarmApi.Data;
using MongoDB.Driver;
using AquaFarmApi.Models;

namespace AquaFarmApi.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        // Returns the logged-in user's own MongoDB ID
        protected string GetUserId() =>
            User.FindFirst("userId")?.Value ?? "";

        // Returns the ID to use for ALL data queries:
        //   Admin  → their own ID (sees their own data)
        //   Viewer → their LinkedAdminId (transparently sees Admin's data)
        protected async Task<string> GetQueryUserId(MongoDbContext db)
        {
            var uid = GetUserId();
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

            if (role == "Viewer")
            {
                var user = await db.Users
                    .Find(u => u.Id == uid)
                    .FirstOrDefaultAsync();

                if (user != null && !string.IsNullOrEmpty(user.LinkedAdminId))
                    return user.LinkedAdminId;
            }

            return uid;
        }

        protected bool IsAdmin() =>
            User.FindFirst(ClaimTypes.Role)?.Value == "Admin";

        protected bool IsViewer() =>
            User.FindFirst(ClaimTypes.Role)?.Value == "Viewer";

        // Call at the top of POST/PUT/DELETE to block Viewers from modifying data.
        // Returns 403 for Viewers, null for Admins (safe to proceed).
        protected IActionResult? BlockViewer()
        {
            if (IsViewer())
                return StatusCode(403, new { message = "Viewers cannot modify data." });
            return null;
        }
    }
}