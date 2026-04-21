using AttendanceSystem.API.Data;
using AttendanceSystem.API.Hubs;
using AttendanceSystem.Shared.DTOs;
using AttendanceSystem.Shared.Models;
using Microsoft.AspNetCore.SignalR;
using MongoDB.Driver;

namespace AttendanceSystem.API.Services;

public class AttendanceService
{
    private readonly MongoDbContext _context;
    private readonly StudentService _studentService;
    private readonly RoomService _roomService;
    private readonly SessionService _sessionService;
    private readonly IHubContext<AttendanceHub> _hubContext;

    public AttendanceService(
        MongoDbContext context,
        StudentService studentService,
        RoomService roomService,
        SessionService sessionService,
        IHubContext<AttendanceHub> hubContext)
    {
        _context = context;
        _studentService = studentService;
        _roomService = roomService;
        _sessionService = sessionService;
        _hubContext = hubContext;
    }

    public async Task<ScanResponse> ProcessScanAsync(ScanRequest request)
    {
        // 1. Validate reader
        var room = await _roomService.GetByReaderKeyAsync(request.ReaderKey);
        if (room == null)
            return new ScanResponse { Success = false, Message = "Unknown reader. Not registered." };

        // 2. Find active session for this room
        var session = await _sessionService.GetActiveSessionForRoomAsync(room.Id);
        if (session == null)
            return new ScanResponse { Success = false, Message = "No active session in this room right now." };

        // 3. Identify student by card UID
        var student = await _studentService.GetByCardUidAsync(request.CardUid);
        if (student == null)
            return new ScanResponse { Success = false, Message = "Card not registered. Unknown student." };

        // 4. Check if student is enrolled in this unit
        if (!student.EnrolledUnitIds.Contains(session.UnitId))
            return new ScanResponse { Success = false, Message = $"{student.FirstName} {student.LastName} is not enrolled in this unit." };

        // 5. Check for duplicate scan
        var existing = await _context.AttendanceLogs
            .Find(a => a.SessionId == session.Id && a.StudentId == student.Id)
            .FirstOrDefaultAsync();

        if (existing != null)
            return new ScanResponse
            {
                Success = true,
                Message = "Already marked present.",
                StudentName = $"{student.FirstName} {student.LastName}",
                Status = existing.Status.ToString()
            };

        // 6. Determine on-time vs late
        var scanTime = request.ScanTime == default ? DateTime.UtcNow : request.ScanTime;
        var lateThreshold = session.StartTime.AddMinutes(session.LateThresholdMinutes);
        var status = scanTime <= lateThreshold ? AttendanceStatus.OnTime : AttendanceStatus.Late;

        // 7. Create attendance log
        var log = new AttendanceLog
        {
            SessionId = session.Id,
            StudentId = student.Id,
            CardUid = request.CardUid,
            ScanTime = scanTime,
            Status = status,
            RoomId = room.Id
        };

        await _context.AttendanceLogs.InsertOneAsync(log);

        var studentName = $"{student.FirstName} {student.LastName}";

        // 8. Push real-time update via SignalR
        await _hubContext.Clients.All.SendAsync("AttendanceRecorded", new
        {
            log.Id,
            StudentName = studentName,
            student.StudentNumber,
            Status = status.ToString(),
            log.ScanTime,
            SessionId = session.Id,
            RoomName = room.Name
        });

        return new ScanResponse
        {
            Success = true,
            Message = status == AttendanceStatus.OnTime ? "Marked present - On Time" : "Marked present - Late",
            StudentName = studentName,
            Status = status.ToString()
        };
    }

    public async Task<List<AttendanceLog>> GetBySessionIdAsync(string sessionId) =>
        await _context.AttendanceLogs.Find(a => a.SessionId == sessionId).ToListAsync();

    public async Task<List<AttendanceLog>> GetByStudentIdAsync(string studentId) =>
        await _context.AttendanceLogs.Find(a => a.StudentId == studentId).ToListAsync();

    public async Task<List<AttendanceReportItem>> GetReportAsync(string unitId, DateTime? from, DateTime? to)
    {
        var unit = await _context.Units.Find(u => u.Id == unitId).FirstOrDefaultAsync();
        if (unit == null) return [];

        var sessionFilter = Builders<Session>.Filter.Eq(s => s.UnitId, unitId);
        if (from.HasValue)
            sessionFilter &= Builders<Session>.Filter.Gte(s => s.Date, from.Value);
        if (to.HasValue)
            sessionFilter &= Builders<Session>.Filter.Lte(s => s.Date, to.Value);

        var sessions = await _context.Sessions.Find(sessionFilter).ToListAsync();
        var sessionIds = sessions.Select(s => s.Id).ToList();

        var logs = await _context.AttendanceLogs
            .Find(a => sessionIds.Contains(a.SessionId))
            .ToListAsync();

        var students = await _studentService.GetByUnitIdAsync(unitId);
        var studentDict = students.ToDictionary(s => s.Id);

        var report = new List<AttendanceReportItem>();

        foreach (var session in sessions)
        {
            foreach (var student in students)
            {
                var log = logs.FirstOrDefault(l => l.SessionId == session.Id && l.StudentId == student.Id);
                report.Add(new AttendanceReportItem
                {
                    StudentNumber = student.StudentNumber,
                    StudentName = $"{student.FirstName} {student.LastName}",
                    UnitCode = unit.Code,
                    UnitName = unit.Name,
                    SessionDate = session.Date,
                    ScanTime = log?.ScanTime,
                    Status = log?.Status.ToString() ?? AttendanceStatus.Absent.ToString()
                });
            }
        }

        return report;
    }
}
