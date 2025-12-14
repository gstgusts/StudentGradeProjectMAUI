using StudentGradeProjectMAUI.Data.Models;

namespace StudentGradeProjectMAUI.Data.Interfaces
{
    public interface IDataRepository
    {
        Task<Student[]> GetStudentsAsync();

        Task<Grade[]> GetStudentGradesAsync(int studentId);

        Task DeleteGrade(int studentId, int gradeId);
        Task UpdateStudentAsync(Student student);
    }
}
