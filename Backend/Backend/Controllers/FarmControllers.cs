using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MekalaMitra.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoatsController : ControllerBase
{
    private readonly AppDbContext _db;
    public GoatsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Goats.OrderByDescending(g => g.Id).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Goat goat)
    {
        _db.Goats.Add(goat);
        await _db.SaveChangesAsync();
        return Ok(goat);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Goat updated)
    {
        var goat = await _db.Goats.FindAsync(id);
        if (goat == null) return NotFound();
        goat.Status = updated.Status;
        goat.Breed = updated.Breed;
        goat.MotherTagId = updated.MotherTagId;
        await _db.SaveChangesAsync();
        return Ok(goat);
    }
}

public record BulkWeightRequest(string WeighedDate, string RecordedBy, List<WeightItemDto> Entries);
public record WeightItemDto(int GoatId, decimal WeightKg, string? Notes);

[ApiController]
[Route("api/[controller]")]
public class WeightsController : ControllerBase
{
    private readonly AppDbContext _db;
    public WeightsController(AppDbContext db) => _db = db;

    [HttpGet("goat/{goatId}")]
    public async Task<IActionResult> GetByGoat(int goatId) =>
        Ok(await _db.WeightLogs.Where(w => w.GoatId == goatId).OrderByDescending(w => w.Id).ToListAsync());

    [HttpPost("bulk")]
    public async Task<IActionResult> SaveBulk(BulkWeightRequest request)
    {
        var results = new List<object>();
        var currentDate = DateOnly.Parse(request.WeighedDate);

        foreach (var item in request.Entries)
        {
            var goat = await _db.Goats.FindAsync(item.GoatId);
            if (goat == null) continue;

            var lastLog = await _db.WeightLogs
                .Where(w => w.GoatId == item.GoatId)
                .OrderByDescending(w => w.Id)
                .FirstOrDefaultAsync();

            int daysDiff = 0;
            int adgGrams = 0;

            if (lastLog != null && DateOnly.TryParse(lastLog.WeighedDate, out var prevDate))
            {
                daysDiff = Math.Max(1, currentDate.DayNumber - prevDate.DayNumber);
                adgGrams = (int)Math.Round(((item.WeightKg - lastLog.WeightKg) * 1000m) / daysDiff);
            }

            var log = new WeightLog
            {
                GoatId = item.GoatId,
                WeighedDate = request.WeighedDate,
                WeightKg = item.WeightKg,
                DaysSinceLastWeighing = daysDiff,
                AdgGrams = adgGrams,
                RecordedBy = request.RecordedBy,
                Notes = item.Notes
            };

            _db.WeightLogs.Add(log);
            goat.LatestWeightKg = item.WeightKg;
            if (lastLog != null) goat.LatestAdgGrams = adgGrams;

            results.Add(new { goatId = goat.Id, weightKg = item.WeightKg, adgGrams = goat.LatestAdgGrams });
        }

        await _db.SaveChangesAsync();
        return Ok(results);
    }
}

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _db;
    public HealthController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.HealthRecords.OrderByDescending(h => h.Id).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(HealthRecord record)
    {
        var done = DateOnly.Parse(record.DoneDate);
        int daysToAdd = record.RecordType switch
        {
            "Deworming" => 90,
            "ET" or "FMD" => 180,
            "PPR" => 1095,
            _ => 30
        };

        record.NextDueDate = done.AddDays(daysToAdd).ToString("yyyy-MM-dd");
        record.Target = record.IsWholeHerd ? "Whole Herd" : (record.GoatTagNumber ?? "Single Goat");

        _db.HealthRecords.Add(record);
        await _db.SaveChangesAsync();
        return Ok(record);
    }
}

[ApiController]
[Route("api/[controller]")]
public class BreedingController : ControllerBase
{
    private readonly AppDbContext _db;
    public BreedingController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.BreedingRecords.OrderByDescending(b => b.Id).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(BreedingRecord record)
    {
        var mating = DateOnly.Parse(record.MatingDate);
        record.ExpectedDeliveryDate = mating.AddDays(150).ToString("yyyy-MM-dd");

        var doe = await _db.Goats.FirstOrDefaultAsync(g => g.TagNumber == record.DoeTag);
        if (doe != null) doe.Status = "Pregnant";

        _db.BreedingRecords.Add(record);
        await _db.SaveChangesAsync();
        return Ok(record);
    }
}

[ApiController]
[Route("api/[controller]")]
public class LedgerController : ControllerBase
{
    private readonly AppDbContext _db;
    public LedgerController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.LedgerEntries.OrderByDescending(l => l.Id).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(LedgerEntry entry)
    {
        _db.LedgerEntries.Add(entry);
        await _db.SaveChangesAsync();
        return Ok(entry);
    }
}

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetSummary()
    {
        var activeGoats = await _db.Goats.CountAsync(g => g.Status != "Sold" && g.Status != "Deceased");
        var pregnantDoes = await _db.Goats.CountAsync(g => g.Status == "Pregnant");
        var adgList = await _db.Goats.Where(g => g.LatestAdgGrams != null).Select(g => g.LatestAdgGrams!.Value).ToListAsync();
        var avgAdg = adgList.Any() ? (int)Math.Round(adgList.Average()) : 0;

        var nextWeek = DateOnly.FromDateTime(DateTime.Today.AddDays(7)).ToString("yyyy-MM-dd");
        var dueHealth = await _db.HealthRecords
            .Where(h => string.Compare(h.NextDueDate, nextWeek) <= 0)
            .OrderBy(h => h.NextDueDate)
            .Take(5)
            .ToListAsync();

        var alerts = dueHealth.Select(h => new
        {
            id = h.Id,
            type = h.RecordType,
            target = h.Target,
            dueDate = h.NextDueDate,
            status = "Due Soon"
        }).ToList();

        return Ok(new
        {
            activeGoats,
            pregnantDoes,
            avgAdgGrams = avgAdg,
            dueVaccinesCount = dueHealth.Count,
            upcomingAlerts = alerts
        });
    }
}
