using AttendanceSystem.Shared.Models;
using MongoDB.Driver;
using AttendanceSystem.API.Data;

namespace AttendanceSystem.API.Services;

public class UserService
{
    private readonly MongoDbContext _context;

    public UserService(MongoDbContext context) => _context = context;

    public async Task<List<User>> GetAllAsync() =>
        await _context.Users.Find(_ => true).ToListAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await _context.Users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<User?> GetByUsernameAsync(string username) =>
        await _context.Users.Find(u => u.Username == username).FirstOrDefaultAsync();

    public async Task<User> CreateAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        await _context.Users.InsertOneAsync(user);
        return user;
    }

    public async Task UpdateAsync(string id, User user) =>
        await _context.Users.ReplaceOneAsync(u => u.Id == id, user);

    public async Task DeleteAsync(string id) =>
        await _context.Users.DeleteOneAsync(u => u.Id == id);
}
