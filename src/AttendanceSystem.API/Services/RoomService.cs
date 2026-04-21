using AttendanceSystem.API.Data;
using AttendanceSystem.Shared.Models;
using MongoDB.Driver;

namespace AttendanceSystem.API.Services;

public class RoomService
{
    private readonly MongoDbContext _context;

    public RoomService(MongoDbContext context) => _context = context;

    public async Task<List<Room>> GetAllAsync() =>
        await _context.Rooms.Find(_ => true).ToListAsync();

    public async Task<Room?> GetByIdAsync(string id) =>
        await _context.Rooms.Find(r => r.Id == id).FirstOrDefaultAsync();

    public async Task<Room?> GetByReaderKeyAsync(string readerKey) =>
        await _context.Rooms.Find(r => r.ReaderKey == readerKey).FirstOrDefaultAsync();

    public async Task<Room> CreateAsync(Room room)
    {
        room.CreatedAt = DateTime.UtcNow;
        await _context.Rooms.InsertOneAsync(room);
        return room;
    }

    public async Task UpdateAsync(string id, Room room) =>
        await _context.Rooms.ReplaceOneAsync(r => r.Id == id, room);

    public async Task DeleteAsync(string id) =>
        await _context.Rooms.DeleteOneAsync(r => r.Id == id);
}
