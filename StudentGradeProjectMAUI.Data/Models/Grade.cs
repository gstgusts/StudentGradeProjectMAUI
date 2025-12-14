namespace StudentGradeProjectMAUI.Data.Models
{
    public class Grade
    {
        public int Id { get; set; }

        public string Subject { get; set; }

        public int? Value { get; set; }

        public string? Comment { get; set; }

        public DateTime? Date { get; set; }
    }
}
