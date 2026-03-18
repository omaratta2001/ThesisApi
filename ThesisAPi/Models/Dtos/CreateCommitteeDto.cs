namespace ThesisAPi.Models.Dtos
{
    public class CreateCommitteeDto
    {
        public int DiscussionId { get; set; }

        public int FacultyId { get; set; }

        public string Role { get; set; }
    }
}
