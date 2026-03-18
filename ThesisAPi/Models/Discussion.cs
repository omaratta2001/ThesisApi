using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ThesisAPi.Models
{
    public class Discussion
    {
        [Key]
        public int DiscussionId { get; set; }

        public int ThesisId { get; set; }

        [ForeignKey("ThesisId")]
        public Thesis? Thesis { get; set; }

        public DateTime DiscussionDate { get; set; }

        public DateTime GrantDate { get; set; }

        public string Grade { get; set; }

        public ICollection<Committee>? Committees { get; set; }
    }
}
