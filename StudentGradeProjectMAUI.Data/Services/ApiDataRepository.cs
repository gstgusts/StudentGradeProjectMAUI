using StudentGradeProjectMAUI.Data.Interfaces;
using StudentGradeProjectMAUI.Data.Models;

namespace StudentGradeProjectMAUI.Data.Services
{
    public class ApiDataRepository : IDataRepository
    {
        private readonly IStudentApiClient _studentApiClient;

        public ApiDataRepository(IStudentApiClient apiClient)
        {
            _studentApiClient = apiClient;
        }

        public async Task DeleteGrade(int studentId, int gradeId)
        {
            await _studentApiClient
                .DeleteItemAsync($"{StudentApiConstants.StudentsUrl}/{studentId}/{StudentApiConstants.GradesUrl}/{gradeId}");
        }

        public async Task<Grade[]> GetStudentGradesAsync(int studentId)
        {
            var result = await _studentApiClient
                .GetItemsAsync<Grade>($"{StudentApiConstants.StudentsUrl}/{studentId}/{StudentApiConstants.GradesUrl}");
            return result;
        }

        public async Task<Student[]> GetStudentsAsync()
        {
           var result =  await _studentApiClient.GetItemsAsync<Student>(StudentApiConstants.StudentsUrl);
           return result;
        }

        public async Task UpdateStudentAsync(Student student)
        {
            await _studentApiClient.UpdateItemAsync<Student>($"{StudentApiConstants.StudentsUrl}/{student.Id}", student);
        }
    }
}
