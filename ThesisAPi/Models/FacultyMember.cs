using System.ComponentModel.DataAnnotations;

namespace ThesisAPi.Models
{
    public class FacultyMember
    {
        [Key]
        public int FacultyId { get; set; }

        public string? Name { get; set; }

        public string? NationalId { get; set; }

        public string? AcademicDegree { get; set; }

        public string? Department { get; set; }

        public string? Specialization { get; set; }

        public bool IsExternal { get; set; }

        public ICollection<Supervision>? Supervisions { get; set; }

        public ICollection<Committee>? Committees { get; set; }
    }
}
