using AttendanceSystem.Shared.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AttendanceSystem.API.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<Settings.MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);

        CreateIndexes();
    }


    public IMongoCollection<Student> Students => _database.GetCollection<Student>("students");
    public IMongoCollection<Unit> Units => _database.GetCollection<Unit>("units");
    public IMongoCollection<Room> Rooms => _database.GetCollection<Room>("rooms");
    public IMongoCollection<Session> Sessions => _database.GetCollection<Session>("sessions");
    public IMongoCollection<AttendanceLog> AttendanceLogs => _database.GetCollection<AttendanceLog>("attendanceLogs");
    public IMongoCollection<User> Users => _database.GetCollection<User>("users");

    private void CreateIndexes()
    {
        // Unique index on student card UID
        Students.Indexes.CreateOne(new CreateIndexModel<Student>(
            Builders<Student>.IndexKeys.Ascending(s => s.CardUid),
            new CreateIndexOptions { Unique = true }));

        // Unique index on student number
        Students.Indexes.CreateOne(new CreateIndexModel<Student>(
            Builders<Student>.IndexKeys.Ascending(s => s.StudentNumber),
            new CreateIndexOptions { Unique = true }));

        // Compound index for duplicate scan prevention
        AttendanceLogs.Indexes.CreateOne(new CreateIndexModel<AttendanceLog>(
            Builders<AttendanceLog>.IndexKeys
                .Ascending(a => a.SessionId)
                .Ascending(a => a.StudentId),
            new CreateIndexOptions { Unique = true }));

        // Index on room reader key for fast lookup
        Rooms.Indexes.CreateOne(new CreateIndexModel<Room>(
            Builders<Room>.IndexKeys.Ascending(r => r.ReaderKey),
            new CreateIndexOptions { Unique = true }));

        // Index on unit code
        Units.Indexes.CreateOne(new CreateIndexModel<Unit>(
            Builders<Unit>.IndexKeys.Ascending(u => u.Code),
            new CreateIndexOptions { Unique = true }));
    }
}
