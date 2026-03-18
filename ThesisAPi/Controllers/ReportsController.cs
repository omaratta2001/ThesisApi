using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThesisAPi.Data;
using ThesisAPi.Models.Dtos;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly DbContexts _context;

    public ReportsController(DbContexts context)
    {
        _context = context;
    }

    // 📊 Theses per Department
    [HttpGet("department")]
    public async Task<IActionResult> ByDepartment()
    {
        var result = await _context.Thesises
            .GroupBy(t => t.Department)
            .Select(g => new DepartmentReportDto
            {
                Department = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(result);
    }

    // 📊 Theses per Specialization
    [HttpGet("specialization")]
    public async Task<IActionResult> BySpecialization()
    {
        var result = await _context.Thesises
            .GroupBy(t => t.Specialization)
            .Select(g => new SpecializationReportDto
            {
                Specialization = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(result);
    }

    // 📊 Active Theses (not discussed yet)
    [HttpGet("active")]
    public async Task<IActionResult> ActiveThesis()
    {
        var result = await _context.Thesises
            .Where(t => !_context.Discussions
                .Any(d => d.ThesisId == t.ThesisId))
            .Select(t => new ActiveThesisDto
            {
                ThesisId = t.ThesisId,
                Title = t.Title,
                ResearcherName = t.ResearcherName,
                Department = t.Department,
                Specialization = t.Specialization
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("count/master/registered")]
    public async Task<IActionResult> MasterRegistered()
    {
        var count = await _context.Thesises
            .Where(t => t.ThesisType == "ماجستير")
            .CountAsync();

        return Ok(count);
    }
    [HttpGet("count/master/discussed")]
    public async Task<IActionResult> MasterDiscussed()
    {
        var count = await _context.Discussions
            .Where(d => d.Thesis.ThesisType == "ماجستير")
            .CountAsync();

        return Ok(count);
    }
    [HttpGet("count/phd/discussed")]
    public async Task<IActionResult> PhdDiscussed()
    {
        var count = await _context.Discussions
            .Where(d => d.Thesis.ThesisType == "دكتوراه")
            .CountAsync();

        return Ok(count);
    }
    [HttpGet("count/phd/registered")]
    public async Task<IActionResult> PhdRegistered()
    {
        var count = await _context.Thesises
            .Where(t => t.ThesisType == "دكتوراه")
            .CountAsync();

        return Ok(count);
    }

    public class DepartmentCountDto
    {
        public string Department { get; set; }
        public int Count { get; set; }
    }

    [HttpGet("department/registered")]
    public async Task<IActionResult> RegisteredByDepartment()
    {
        var result = await _context.Thesises
            .GroupBy(t => t.Department)
            .Select(g => new DepartmentCountDto
            {
                Department = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("department/discussed")]
    public async Task<IActionResult> DiscussedByDepartment()
    {
        var result = await _context.Discussions
            .GroupBy(d => d.Thesis.Department)
            .Select(g => new DepartmentCountDto
            {
                Department = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(result);
    }

    public class SpecializationCountDto
    {
        public string Specialization { get; set; }
        public int Count { get; set; }
    }

    [HttpGet("specialization/discussed")]
    public async Task<IActionResult> DiscussedBySpecialization()
    {
        var result = await _context.Discussions
            .GroupBy(d => d.Thesis.Specialization)
            .Select(g => new SpecializationCountDto
            {
                Specialization = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var masterRegistered = await _context.Thesises
            .CountAsync(t => t.ThesisType == "ماجستير");

        var phdRegistered = await _context.Thesises
            .CountAsync(t => t.ThesisType == "دكتوراه");

        var masterDiscussed = await _context.Discussions
            .CountAsync(d => d.Thesis.ThesisType == "ماجستير");

        var phdDiscussed = await _context.Discussions
            .CountAsync(d => d.Thesis.ThesisType == "دكتوراه");

        return Ok(new
        {
            masterRegistered,
            phdRegistered,
            masterDiscussed,
            phdDiscussed
        });
    }

    [HttpGet("date")]
    public async Task<IActionResult> ByDate(int from, int to)
    {
        var result = await _context.Discussions
            .Where(d => d.DiscussionDate.Year >= from && d.DiscussionDate.Year <= to)
            .Select(d => new
            {
                d.DiscussionId,
                ThesisTitle = d.Thesis.Title,
                d.DiscussionDate,
                d.Grade
            })
            .ToListAsync();

        return Ok(result);
    }
}