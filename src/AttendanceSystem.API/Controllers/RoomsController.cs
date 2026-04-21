using AttendanceSystem.API.Services;
using AttendanceSystem.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AttendanceSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly RoomService _service;

    public RoomsController(RoomService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Room>>> GetAll() =>
        await _service.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Room>> GetById(string id)
    {
        var room = await _service.GetByIdAsync(id);
        return room is null ? NotFound() : room;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<ActionResult<Room>> Create(Room room)
    {
        var created = await _service.CreateAsync(room);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<IActionResult> Update(string id, Room room)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        room.Id = id;
        await _service.UpdateAsync(id, room);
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
