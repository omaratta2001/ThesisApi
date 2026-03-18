using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThesisAPi.Data;
using ThesisAPi.Models;

namespace ThesisAPi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ThesesController : ControllerBase
    {
        private readonly DbContexts _context;

        public ThesesController(DbContexts context)
        {
            _context = context;
        }

        // GET: api/theses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Thesis>>> GetTheses()
        {
            return await _context.Thesises.ToListAsync();
        }

        // GET: api/theses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Thesis>> GetThesis(int id)
        {
            var thesis = await _context.Thesises.FindAsync(id);

            if (thesis == null)
                return NotFound();

            return thesis;
        }
        public class CreateThesisDto
        {
            public string Title { get; set; }

            public string ResearcherName { get; set; }

            public string ThesisType { get; set; }

            public string Department { get; set; }

            public string Specialization { get; set; }

            public DateTime RegistrationDepartmentDate { get; set; }

            public DateTime RegistrationUniversityDate { get; set; }
        }
        // POST: api/theses
        [HttpPost]
        
        public async Task<IActionResult> CreateThesis(CreateThesisDto dto)
        {
            var thesis = new Thesis
            {
                Title = dto.Title,
                ResearcherName = dto.ResearcherName,
                ThesisType = dto.ThesisType,
                Department = dto.Department,
                Specialization = dto.Specialization,
                RegistrationDepartmentDate = dto.RegistrationDepartmentDate,
                RegistrationUniversityDate = dto.RegistrationUniversityDate
            };

            _context.Thesises.Add(thesis);
            await _context.SaveChangesAsync();

            return Ok(thesis);
        }

        public class UpdateThesisDto
        {
            public string Title { get; set; }

            public string ResearcherName { get; set; }

            public string ThesisType { get; set; }

            public string Department { get; set; }

            public string Specialization { get; set; }

            public DateTime RegistrationDepartmentDate { get; set; }

            public DateTime RegistrationUniversityDate { get; set; }
        }

        // PUT: api/theses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateThesis(int id, UpdateThesisDto dto)
        {
            var thesis = await _context.Thesises.FindAsync(id);

            if (thesis == null)
                return NotFound();

            thesis.Title = dto.Title;
            thesis.ResearcherName = dto.ResearcherName;
            thesis.ThesisType = dto.ThesisType;
            thesis.Department = dto.Department;
            thesis.Specialization = dto.Specialization;
            thesis.RegistrationDepartmentDate = dto.RegistrationDepartmentDate;
            thesis.RegistrationUniversityDate = dto.RegistrationUniversityDate;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        public class ThesisSimpleDto
        {
            public int ThesisId { get; set; }
            public string Title { get; set; }
            public string ResearcherName { get; set; }
            public string ThesisType { get; set; }
            public string Department { get; set; }
        }

        [HttpGet("registered")]
        public async Task<IActionResult> RegisteredTheses()
        {
            var result = await _context.Thesises
                .Where(t => !_context.Discussions
                    .Any(d => d.ThesisId == t.ThesisId))
                .OrderByDescending(t => t.RegistrationUniversityDate) // 🔥 الترتيب
                .Select(t => new ThesisSimpleDto
                {
                    ThesisId = t.ThesisId,
                    Title = t.Title,
                    ResearcherName = t.ResearcherName,
                    ThesisType = t.ThesisType,
                    Department = t.Department
                })
                .ToListAsync();

            return Ok(result);
        }

        public class DiscussedThesisDto
        {
            public int ThesisId { get; set; }
            public string Title { get; set; }
            public string ResearcherName { get; set; }
            public string ThesisType { get; set; }
            public string Department { get; set; }
            public DateTime DiscussionDate { get; set; }
            public string Grade { get; set; }
        }

        [HttpGet("discussed")]
        public async Task<IActionResult> DiscussedTheses()
        {
            var result = await _context.Discussions
                .Include(d => d.Thesis)
                .OrderByDescending(d => d.DiscussionDate) // 🔥 الترتيب
                .Select(d => new DiscussedThesisDto
                {
                    ThesisId = d.Thesis.ThesisId,
                    Title = d.Thesis.Title,
                    ResearcherName = d.Thesis.ResearcherName,
                    ThesisType = d.Thesis.ThesisType,
                    Department = d.Thesis.Department,
                    DiscussionDate = d.DiscussionDate,
                    Grade = d.Grade
                })
                .ToListAsync();

            return Ok(result);
        }

        // DELETE: api/theses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteThesis(int id)
        {
            var thesis = await _context.Thesises.FindAsync(id);

            if (thesis == null)
                return NotFound();

            _context.Thesises.Remove(thesis);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}