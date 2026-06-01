using Microsoft.Data.SqlClient;
using SchoolAPI_ADONET.Helpers;
using SchoolAPI_ADONET.Interfaces;
using SchoolAPI_ADONET.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace SchoolAPI_ADONET.DAL
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DbHelper _dbHelper;

        public StudentRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<List<Student>> GetAllStudents()
        {
            var students = new List<Student>();
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "SELECT Id, Name, Age, Course FROM Students";
            using var command = new SqlCommand(query, connection);
            
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                students.Add(new Student
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Age = reader.GetInt32(2),
                    Course = reader.GetString(3)
                });
            }
            return students;
        }

        public async Task<Student?> GetStudentById(int id)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "SELECT Id, Name, Age, Course FROM Students WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Student
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Age = reader.GetInt32(2),
                    Course = reader.GetString(3)
                };
            }
            return null;
        }

        public async Task<int> CreateStudent(Student student)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "INSERT INTO Students (Name, Age, Course) VALUES (@Name, @Age, @Course); SELECT SCOPE_IDENTITY();";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Course", student.Course);
            
            var newId = await command.ExecuteScalarAsync();
            return Convert.ToInt32(newId);
        }

        public async Task<bool> UpdateStudent(Student student)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "UPDATE Students SET Name = @Name, Age = @Age, Course = @Course WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", student.Id);
            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Course", student.Course);
            
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteStudent(int id)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "DELETE FROM Students WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}