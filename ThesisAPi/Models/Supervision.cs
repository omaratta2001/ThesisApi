using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ThesisAPi.Models
{
    public class Supervision
    {
        [Key]
        public int SupervisionId { get; set; }

        public int ThesisId { get; set; }

        [ForeignKey("ThesisId")]
        public Thesis? Thesis { get; set; }

        public int FacultyId { get; set; }

        [ForeignKey("FacultyId")]
        public FacultyMember? FacultyMember { get; set; }

        public string? Role { get; set; }
    }
}
