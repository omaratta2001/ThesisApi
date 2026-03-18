using Microsoft.AspNetCore.Mvc;
using ThesisAPi.Data;
using ThesisAPi.Models.Dtos;
using ThesisAPi.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class DiscussionController : ControllerBase
{
    private readonly DbContexts _context;

    public DiscussionController(DbContexts context)
    {
        _context = context;
    }
    public class DiscussionResponseDto
    {
        public int DiscussionId { get; set; }
        public string ThesisTitle { get; set; }
        public DateTime DiscussionDate { get; set; }
        public DateTime GrantDate { get; set; }
        public string Grade { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDiscussionDto dto)
    {
        // check thesis exists
        var thesis = await _context.Thesises.FindAsync(dto.ThesisId);
        if (thesis == null)
            return BadRequest("Thesis not found");

        var discussion = new Discussion
        {
            ThesisId = dto.ThesisId,
            DiscussionDate = dto.DiscussionDate,
            GrantDate = dto.GrantDate,
            Grade = dto.Grade
        };

        _context.Discussions.Add(discussion);
        await _context.SaveChangesAsync();

        var result = await _context.Discussions
            .Include(d => d.Thesis)
            .Where(d => d.DiscussionId == discussion.DiscussionId)
            .Select(d => new DiscussionResponseDto
            {
                DiscussionId = d.DiscussionId,
                ThesisTitle = d.Thesis.Title,
                DiscussionDate = d.DiscussionDate,
                GrantDate = d.GrantDate,
                Grade = d.Grade
            })
            .FirstOrDefaultAsync();

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _context.Discussions
            .Include(d => d.Thesis)
            .Select(d => new DiscussionResponseDto
            {
                DiscussionId = d.DiscussionId,
                ThesisTitle = d.Thesis.Title,
                DiscussionDate = d.DiscussionDate,
                GrantDate = d.GrantDate,
                Grade = d.Grade
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("thesis/{thesisId}")]
    public async Task<IActionResult> GetByThesis(int thesisId)
    {
        var discussion = await _context.Discussions
            .Where(d => d.ThesisId == thesisId)
            .Include(d => d.Thesis)
            .Select(d => new DiscussionResponseDto
            {
                DiscussionId = d.DiscussionId,
                ThesisTitle = d.Thesis.Title,
                DiscussionDate = d.DiscussionDate,
                GrantDate = d.GrantDate,
                Grade = d.Grade
            })
            .FirstOrDefaultAsync();

        if (discussion == null)
            return NotFound();

        return Ok(discussion);
    }
}