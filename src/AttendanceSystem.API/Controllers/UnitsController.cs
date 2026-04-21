using AttendanceSystem.API.Services;
using AttendanceSystem.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AttendanceSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UnitsController : ControllerBase
{
    private readonly UnitService _service;

    public UnitsController(UnitService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Unit>>> GetAll() =>
        await _service.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Unit>> GetById(string id)
    {
        var unit = await _service.GetByIdAsync(id);
        return unit is null ? NotFound() : unit;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<ActionResult<Unit>> Create(Unit unit)
    {
        var created = await _service.CreateAsync(unit);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<IActionResult> Update(string id, Unit unit)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        unit.Id = id;
        await _service.UpdateAsync(id, unit);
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
