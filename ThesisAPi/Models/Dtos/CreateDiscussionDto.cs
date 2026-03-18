namespace ThesisAPi.Models.Dtos
{
    public class CreateDiscussionDto
    {
        public int ThesisId { get; set; }

        public DateTime DiscussionDate { get; set; }

        public DateTime GrantDate { get; set; }

        public string Grade { get; set; }
    }
}
