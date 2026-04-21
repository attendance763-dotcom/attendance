using AttendanceSystem.API.Services;
using AttendanceSystem.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AttendanceSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SessionsController : ControllerBase
{
    private readonly SessionService _service;

    public SessionsController(SessionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Session>>> GetAll() =>
        await _service.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Session>> GetById(string id)
    {
        var session = await _service.GetByIdAsync(id);
        return session is null ? NotFound() : session;
    }

    [HttpGet("by-unit/{unitId}")]
    public async Task<ActionResult<List<Session>>> GetByUnitId(string unitId) =>
        await _service.GetByUnitIdAsync(unitId);

    [HttpGet("by-room/{roomId}")]
    public async Task<ActionResult<List<Session>>> GetByRoomId(string roomId) =>
        await _service.GetByRoomIdAsync(roomId);

    [HttpGet("active/{roomId}")]
    public async Task<ActionResult<Session>> GetActiveForRoom(string roomId)
    {
        var session = await _service.GetActiveSessionForRoomAsync(roomId);
        return session is null ? NotFound() : session;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<ActionResult<Session>> Create(Session session)
    {
        var created = await _service.CreateAsync(session);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<IActionResult> Update(string id, Session session)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        session.Id = id;
        await _service.UpdateAsync(id, session);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        await _service.DeleteAsync(id);
        return NoContent();
    }
}
