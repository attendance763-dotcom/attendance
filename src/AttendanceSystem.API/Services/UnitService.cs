using AttendanceSystem.API.Data;
using AttendanceSystem.Shared.Models;
using MongoDB.Driver;

namespace AttendanceSystem.API.Services;

public class UnitService
{
    private readonly MongoDbContext _context;

    public UnitService(MongoDbContext context) => _context = context;

    public async Task<List<Unit>> GetAllAsync() =>
        await _context.Units.Find(_ => true).ToListAsync();

    public async Task<Unit?> GetByIdAsync(string id) =>
        await _context.Units.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<Unit?> GetByCodeAsync(string code) =>
        await _context.Units.Find(u => u.Code == code).FirstOrDefaultAsync();

    public async Task<Unit> CreateAsync(Unit unit)
    {
        unit.CreatedAt = DateTime.UtcNow;
        await _context.Units.InsertOneAsync(unit);
        return unit;
    }

    public async Task UpdateAsync(string id, Unit unit) =>
        await _context.Units.ReplaceOneAsync(u => u.Id == id, unit);

    public async Task DeleteAsync(string id) =>
        await _context.Units.DeleteOneAsync(u => u.Id == id);
}
