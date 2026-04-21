using Microsoft.AspNetCore.Authorization;
using AttendanceSystem.API.Services;
using AttendanceSystem.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.API.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
{
    private readonly StudentService _service;

    public StudentsController(StudentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAll() =>
        await _service.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(string id)
    {
        var student = await _service.GetByIdAsync(id);
        return student is null ? NotFound() : student;
    }

    [HttpGet("by-card/{cardUid}")]
    public async Task<ActionResult<Student>> GetByCardUid(string cardUid)
    {
        var student = await _service.GetByCardUidAsync(cardUid);
        return student is null ? NotFound() : student;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<ActionResult<Student>> Create(Student student)
    {
        var created = await _service.CreateAsync(student);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Lecturer")]
    public async Task<IActionResult> Update(string id, Student student)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();

        student.Id = id;
        await _service.UpdateAsync(id, student);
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
