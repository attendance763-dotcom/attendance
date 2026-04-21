using AttendanceSystem.API.Data;
using AttendanceSystem.Shared.Models;
using MongoDB.Driver;

namespace AttendanceSystem.API.Services;

public class StudentService
{
    private readonly MongoDbContext _context;

    public StudentService(MongoDbContext context) => _context = context;

    public async Task<List<Student>> GetAllAsync() =>
        await _context.Students.Find(_ => true).ToListAsync();

    public async Task<Student?> GetByIdAsync(string id) =>
        await _context.Students.Find(s => s.Id == id).FirstOrDefaultAsync();

    public async Task<Student?> GetByCardUidAsync(string cardUid) =>
        await _context.Students.Find(s => s.CardUid == cardUid).FirstOrDefaultAsync();

    public async Task<Student?> GetByStudentNumberAsync(string studentNumber) =>
        await _context.Students.Find(s => s.StudentNumber == studentNumber).FirstOrDefaultAsync();

    public async Task<Student> CreateAsync(Student student)
    {
        student.CreatedAt = DateTime.UtcNow;
        await _context.Students.InsertOneAsync(student);
        return student;
    }

    public async Task UpdateAsync(string id, Student student) =>
        await _context.Students.ReplaceOneAsync(s => s.Id == id, student);

    public async Task DeleteAsync(string id) =>
        await _context.Students.DeleteOneAsync(s => s.Id == id);

    public async Task<List<Student>> GetByUnitIdAsync(string unitId) =>
        await _context.Students.Find(s => s.EnrolledUnitIds.Contains(unitId)).ToListAsync();
}
