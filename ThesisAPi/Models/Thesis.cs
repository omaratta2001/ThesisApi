using System.ComponentModel.DataAnnotations;

namespace ThesisAPi.Models
{
    public class Thesis
    {
        [Key]
        public int ThesisId { get; set; }

        public string? Title { get; set; }

        public string? ResearcherName { get; set; }

        public string? ThesisType { get; set; }

        public string? Department { get; set; }

        public string? Specialization { get; set; }

        public DateTime RegistrationDepartmentDate { get; set; }

        public DateTime RegistrationUniversityDate { get; set; }

        public ICollection<Supervision>? Supervisions { get; set; }

        public Discussion? Discussion { get; set; }
    }
}
