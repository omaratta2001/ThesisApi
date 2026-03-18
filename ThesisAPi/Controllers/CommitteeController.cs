using Microsoft.AspNetCore.Mvc;
using ThesisAPi.Data;
using ThesisAPi.Models.Dtos;
using ThesisAPi.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class CommitteeController : ControllerBase
{
    private readonly DbContexts _context;

    public CommitteeController(DbContexts context)
    {
        _context = context;
    }

    public class CommitteeResponseDto
    {
        public int CommitteeId { get; set; }
        public string FacultyName { get; set; }
        public string Role { get; set; }
    }

    // ✅ Add Member
    [HttpPost]
    public async Task<IActionResult> AddMember(CreateCommitteeDto dto)
    {
        // check discussion exists
        var discussion = await _context.Discussions.FindAsync(dto.DiscussionId);
        if (discussion == null)
            return BadRequest("Discussion not found");

        // check faculty exists
        var faculty = await _context.FacultyMembers.FindAsync(dto.FacultyId);
        if (faculty == null)
            return BadRequest("Faculty member not found");

        // prevent duplicate
        var exists = await _context.Committees
            .AnyAsync(c => c.DiscussionId == dto.DiscussionId && c.FacultyId == dto.FacultyId);

        if (exists)
            return BadRequest("هذا العضو موجود بالفعل في اللجنة");

        var committee = new Committee
        {
            DiscussionId = dto.DiscussionId,
            FacultyId = dto.FacultyId,
            Role = dto.Role
        };

        _context.Committees.Add(committee);
        await _context.SaveChangesAsync();

        var result = await _context.Committees
            .Where(c => c.CommitteeId == committee.CommitteeId)
            .Include(c => c.FacultyMember)
            .Select(c => new CommitteeResponseDto
            {
                CommitteeId = c.CommitteeId,
                FacultyName = c.FacultyMember.Name,
                Role = c.Role
            })
            .FirstOrDefaultAsync();

        return Ok(result);
    }

    // ✅ Get Committee Members
    [HttpGet("{discussionId}")]
    public async Task<IActionResult> GetCommittee(int discussionId)
    {
        var result = await _context.Committees
            .Where(c => c.DiscussionId == discussionId)
            .Include(c => c.FacultyMember)
            .Select(c => new CommitteeResponseDto
            {
                CommitteeId = c.CommitteeId,
                FacultyName = c.FacultyMember.Name,
                Role = c.Role
            })
            .ToListAsync();

        return Ok(result);
    }
    public class UpdateCommitteeDto
    {
        public string Role { get; set; }
    }
    // ✅ Update Member Role
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCommitteeDto dto)
    {
        var committee = await _context.Committees.FindAsync(id);

        if (committee == null)
            return NotFound();

        committee.Role = dto.Role;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ✅ Delete Member
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var committee = await _context.Committees.FindAsync(id);

        if (committee == null)
            return NotFound();

        _context.Committees.Remove(committee);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}