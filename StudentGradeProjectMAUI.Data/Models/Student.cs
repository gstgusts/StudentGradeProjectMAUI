using System.Text.Json.Serialization;

namespace StudentGradeProjectMAUI.Data.Models
{
    public class Student
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("surname")]
        public string Surname { get; set; }
    }
}
