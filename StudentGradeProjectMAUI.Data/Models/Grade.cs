using System.Text.Json.Serialization;

namespace StudentGradeProjectMAUI.Data.Models
{
    public class Grade
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        [JsonPropertyName("value")]
        public int? Value { get; set; }

        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        [JsonPropertyName("date")]
        public DateTime? Date { get; set; }
    }
}
