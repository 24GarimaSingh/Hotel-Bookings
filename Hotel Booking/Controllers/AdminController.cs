using HotelBookingApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly HotelDbContext _db;
    public AdminController(HotelDbContext db) => _db = db;

    [HttpPost("seed")]
    public IActionResult Seed()
    {
        DbSeeder.Seed(_db);
        return Ok(new { seeded = true });
    }

    [HttpPost("reset")]
    public IActionResult Reset()
    {
        DbSeeder.Reset(_db);
        return Ok(new { reset = true });
    }
}