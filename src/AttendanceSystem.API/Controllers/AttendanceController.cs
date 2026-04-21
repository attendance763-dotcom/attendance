using AttendanceSystem.API.Services;
using AttendanceSystem.Shared.DTOs;
using AttendanceSystem.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AttendanceSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly AttendanceService _service;

    public AttendanceController(AttendanceService service) => _service = service;

    [HttpPost("scan")]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<ActionResult<ScanResponse>> Scan(ScanRequest request) =>
        await _service.ProcessScanAsync(request);

    [HttpGet("by-session/{sessionId}")]
    public async Task<ActionResult<List<AttendanceLog>>> GetBySession(string sessionId) =>
        await _service.GetBySessionIdAsync(sessionId);

    [HttpGet("by-student/{studentId}")]
    public async Task<ActionResult<List<AttendanceLog>>> GetByStudent(string studentId) =>
        await _service.GetByStudentIdAsync(studentId);

    [HttpGet("report/{unitId}")]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<ActionResult<List<AttendanceReportItem>>> GetReport(
        string unitId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to) =>
        await _service.GetReportAsync(unitId, from, to);
}
