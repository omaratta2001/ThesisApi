using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ThesisAPi.Models
{
    public class Committee
    {
        [Key]
        public int CommitteeId { get; set; }

        public int DiscussionId { get; set; }

        [ForeignKey("DiscussionId")]
        public Discussion? Discussion { get; set; }

        public int FacultyId { get; set; }

        [ForeignKey("FacultyId")]
        public FacultyMember? FacultyMember { get; set; }

        public string Role { get; set; }
    }
}
