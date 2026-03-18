using Microsoft.AspNetCore.Mvc;
using ThesisAPi.Data;
using ThesisAPi.Models.Dtos;
using ThesisAPi.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class FacultyController : ControllerBase
{
    private readonly DbContexts _context;

    public FacultyController(DbContexts context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.FacultyMembers.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var faculty = await _context.FacultyMembers.FindAsync(id);

        if (faculty == null)
            return NotFound();

        return Ok(faculty);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFacultyDto dto)
    {
        var faculty = new FacultyMember
        {
            Name = dto.Name,
            NationalId = dto.NationalId,
            AcademicDegree = dto.AcademicDegree,
            Department = dto.Department,
            Specialization = dto.Specialization,
            IsExternal = dto.IsExternal
        };

        _context.FacultyMembers.Add(faculty);
        await _context.SaveChangesAsync();

        return Ok(faculty);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateFacultyDto dto)
    {
        var faculty = await _context.FacultyMembers.FindAsync(id);

        if (faculty == null)
            return NotFound();

        faculty.Name = dto.Name;
        faculty.NationalId = dto.NationalId;
        faculty.AcademicDegree = dto.AcademicDegree;
        faculty.Department = dto.Department;
        faculty.Specialization = dto.Specialization;
        faculty.IsExternal = dto.IsExternal;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var faculty = await _context.FacultyMembers.FindAsync(id);

        if (faculty == null)
            return NotFound();

        _context.FacultyMembers.Remove(faculty);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}