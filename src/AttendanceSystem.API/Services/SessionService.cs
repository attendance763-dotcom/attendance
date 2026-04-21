using AttendanceSystem.API.Data;
using AttendanceSystem.Shared.Models;
using MongoDB.Driver;

namespace AttendanceSystem.API.Services;

public class SessionService
{
    private readonly MongoDbContext _context;

    public SessionService(MongoDbContext context) => _context = context;

    public async Task<List<Session>> GetAllAsync() =>
        await _context.Sessions.Find(_ => true).ToListAsync();

    public async Task<Session?> GetByIdAsync(string id) =>
        await _context.Sessions.Find(s => s.Id == id).FirstOrDefaultAsync();

    public async Task<List<Session>> GetByUnitIdAsync(string unitId) =>
        await _context.Sessions.Find(s => s.UnitId == unitId).ToListAsync();

    public async Task<List<Session>> GetByRoomIdAsync(string roomId) =>
        await _context.Sessions.Find(s => s.RoomId == roomId).ToListAsync();

    public async Task<Session?> GetActiveSessionForRoomAsync(string roomId)
    {
        var now = DateTime.UtcNow;
        return await _context.Sessions
            .Find(s => s.RoomId == roomId && s.IsActive && s.StartTime <= now && s.EndTime >= now)
            .FirstOrDefaultAsync();
    }

    public async Task<Session> CreateAsync(Session session)
    {
        session.CreatedAt = DateTime.UtcNow;
        await _context.Sessions.InsertOneAsync(session);
        return session;
    }

    public async Task UpdateAsync(string id, Session session) =>
        await _context.Sessions.ReplaceOneAsync(s => s.Id == id, session);

    public async Task DeleteAsync(string id) =>
        await _context.Sessions.DeleteOneAsync(s => s.Id == id);
}
