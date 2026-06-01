using SchoolAPI_ADONET.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolAPI_ADONET.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllStudents();
        Task<Student?> GetStudentById(int id);
        Task<int> CreateStudent(Student student);
        Task<bool> UpdateStudent(Student student);
        Task<bool> DeleteStudent(int id);
    }
}