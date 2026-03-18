using Microsoft.AspNetCore.Mvc;
using ThesisAPi.Data;
using ThesisAPi.Models.Dtos;
using ThesisAPi.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class SupervisionController : ControllerBase
{
    private readonly DbContexts _context;

    public SupervisionController(DbContexts context)
    {
        _context = context;
    }

    public class SupervisionResponseDto
    {
        public int SupervisionId { get; set; }
        public string FacultyName { get; set; }
        public string ThesisTitle { get; set; }
        public string Role { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> AddSupervisor(CreateSupervisionDto dto)
    {
        // check duplicate
        var exists = await _context.Supervisions
            .AnyAsync(s => s.ThesisId == dto.ThesisId && s.FacultyId == dto.FacultyId);

        if (exists)
            return BadRequest("هذا المشرف مضاف بالفعل لنفس الرسالة");

        // check thesis exists
        var thesis = await _context.Thesises.FindAsync(dto.ThesisId);
        if (thesis == null)
            return BadRequest("Thesis not found");

        // check faculty exists
        var faculty = await _context.FacultyMembers.FindAsync(dto.FacultyId);
        if (faculty == null)
            return BadRequest("Faculty member not found");

        var supervision = new Supervision
        {
            ThesisId = dto.ThesisId,
            FacultyId = dto.FacultyId,
            Role = dto.Role
        };

        _context.Supervisions.Add(supervision);
        await _context.SaveChangesAsync();

        var result = await _context.Supervisions
            .Include(s => s.Thesis)
            .Include(s => s.FacultyMember)
            .Where(s => s.SupervisionId == supervision.SupervisionId)
            .Select(s => new SupervisionResponseDto
            {
                SupervisionId = s.SupervisionId,
                FacultyName = s.FacultyMember.Name,
                ThesisTitle = s.Thesis.Title,
                Role = s.Role
            })
            .FirstOrDefaultAsync();

        return Ok(result);
    }

    [HttpGet("thesis/{thesisId}")]
    public async Task<IActionResult> GetSupervisors(int thesisId)
    {
        var result = await _context.Supervisions
            .Where(s => s.ThesisId == thesisId)
            .Include(s => s.FacultyMember)
            .Include(s => s.Thesis)
            .Select(s => new SupervisionResponseDto
            {
                SupervisionId = s.SupervisionId,
                FacultyName = s.FacultyMember.Name,
                ThesisTitle = s.Thesis.Title,
                Role = s.Role
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var supervision = await _context.Supervisions.FindAsync(id);

        if (supervision == null)
            return NotFound();

        _context.Supervisions.Remove(supervision);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}