namespace ThesisAPi.Models.Dtos
{
    public class CreateFacultyDto
    {
        public string Name { get; set; }

        public string NationalId { get; set; }

        public string AcademicDegree { get; set; }

        public string Department { get; set; }

        public string Specialization { get; set; }

        public bool IsExternal { get; set; }
    }
}
