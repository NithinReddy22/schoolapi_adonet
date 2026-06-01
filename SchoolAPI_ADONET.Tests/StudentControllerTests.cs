using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolAPI_ADONET.Controllers;
using SchoolAPI_ADONET.Interfaces;
using SchoolAPI_ADONET.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace SchoolAPI_ADONET.Tests
{
    public class StudentControllerTests
    {
        [Fact]
        public async Task GetAll_ReturnsAllStudents_WhenStudentsExist()
        {
            // arrange
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "John Doe", Age = 20, Course = "Computer Science" },
                new Student { Id = 2, Name = "Jane Smith", Age = 22, Course = "Mathematics" }
            };
            
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetAllStudents()).ReturnsAsync(students);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.GetAll();

            // assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudents = Assert.IsType<List<Student>>(okResult.Value);
            Assert.Equal(2, returnedStudents.Count);
        }

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoStudentsExist()
        {
            // arrange
            var students = new List<Student>();
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetAllStudents()).ReturnsAsync(students);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.GetAll();

            // assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudents = Assert.IsType<List<Student>>(okResult.Value);
            Assert.Empty(returnedStudents);
        }

        [Fact]
        public async Task GetById_ReturnsStudent_WhenIdExists()
        {
            // arrange
            var student = new Student { Id = 1, Name = "John Doe", Age = 20, Course = "CS" };
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetStudentById(1)).ReturnsAsync(student);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.GetById(1);

            // assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudent = Assert.IsType<Student>(okResult.Value);
            Assert.Equal(1, returnedStudent.Id);
            Assert.Equal("John Doe", returnedStudent.Name);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenIdDoesNotExist()
        {
            // arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetStudentById(99)).ReturnsAsync((Student?)null);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.GetById(99);

            // assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ValidStudent_ReturnsCreatedAtAction()
        {
            // arrange
            var newStudent = new Student { Name = "New Student", Age = 21, Course = "Physics" };
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.CreateStudent(It.IsAny<Student>())).ReturnsAsync(1);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.Create(newStudent);

            // assert
            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task Update_ValidIdAndStudent_ReturnsNoContent()
        {
            // arrange
            var student = new Student { Id = 1, Name = "Updated Name", Age = 25, Course = "Chemistry" };
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.UpdateStudent(It.IsAny<Student>())).ReturnsAsync(true);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.Update(1, student);

            // assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            // arrange
            var student = new Student { Id = 2, Name = "Mismatch", Age = 25, Course = "Math" };
            var mockRepo = new Mock<IStudentRepository>();
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.Update(1, student);

            // assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Delete_ValidId_ReturnsNoContent()
        {
            // arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.DeleteStudent(1)).ReturnsAsync(true);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.Delete(1);

            // assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_InvalidId_ReturnsNotFound()
        {
            // arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.DeleteStudent(99)).ReturnsAsync(false);
            var controller = new StudentController(mockRepo.Object);

            // act
            var result = await controller.Delete(99);

            // assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}