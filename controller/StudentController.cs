using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs.Student;
using SchoolAPI.DTOs.Student_Profile;
using SchoolAPI.Interface;
using SchoolAPI.mapper;
using SchoolAPI.utils;

namespace SchoolAPI.controller
{
    [ApiController]
    [Route("api/student")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            this._repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _repository.GetStudentsAsync();
            if (students == null)
                return Ok(ResponseHandler.Fail<List<StudentDTO>>("No student found"));

            var studentsDto = students.Select(x => x.ToStudentDto()).ToList();
            return Ok(ResponseHandler.Success(studentsDto, "All students list"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound(ResponseHandler.Fail<StudentDTO>($"Student with id {id} not found"));

            var studentDto = student.ToStudentDto();
            return Ok(ResponseHandler.Success(studentDto, $"Student with id {id} found"));
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] CreateRequestStudentDTO dto)
        {
            var newStudent = dto.ToStudentCreateRequest();

            var student = await _repository.CreateStudentAsync(newStudent);
            if (student == null)
                return Conflict(ResponseHandler.Fail<StudentDTO>("Student Number already exist"));

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                ResponseHandler.Success(student.ToStudentDto(), "Student created")
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] CreateRequestStudentDTO dto)
        {
            var student = dto.ToStudentCreateRequest();
            var studentDto = await _repository.UpdateStudentAsync(id, student);
            if (studentDto == null)
                return NotFound(ResponseHandler.Fail<StudentDTO>($"Student with id {id} not found"));

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = studentDto.Id },
                ResponseHandler.Success(studentDto.ToStudentDto(), $"Student with id {id} updated")
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _repository.DeleteStudentAsync(id);
            if (student == false)
                return NotFound(ResponseHandler.Fail<StudentDTO>($"Student with id {id} not found"));

            return Ok(ResponseHandler.Success<StudentDTO>(null, $"Student with id {id} deleted"));
        }

        [HttpGet("class/{classId}")]
        public async Task<IActionResult> GetStudentsByClassId(int classId)
        {
            var students = await _repository.GetStudentsByClassIdAsync(classId);
            if (students == null)
                return NotFound(ResponseHandler.Fail<List<StudentDTO>>($"Class with id {classId} not found"));

            var studentsDto = students.Select(x => x.ToStudentDto()).ToList();
            return Ok(ResponseHandler.Success(studentsDto, $"Class with id {classId} found"));
        }

        [HttpGet("studentNumber/{studentNumber}")]
        public async Task<IActionResult> GetStudentByNumber(string studentNumber)
        {
            var student = await _repository.GetStudentByNumberAsync(studentNumber);
            if (student == null)
                return NotFound(ResponseHandler.Fail<StudentDTO>($"Student with number {studentNumber} not found"));

            var studentDto = student.ToStudentDto();
            return Ok(ResponseHandler.Success(studentDto, $"Student with number {studentNumber} found"));
        }

        [HttpPost("withStudentProfile")]
        public async Task<IActionResult> CreateStudentWithProfile([FromBody] CreateRequestStudentDWithProfileDTO dto)
        {
            var newStudent = dto.Student.ToStudentCreateRequest();
            var newStudentProfile = dto.StudentProfile.ToStudentProfileCreateRequest();

            var student = await _repository.CreateStudentWithProfileAsync(newStudent, newStudentProfile);
            if (student == null)
                return Conflict(ResponseHandler.Fail<StudentDTO>("Student Number already exist"));

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                ResponseHandler.Success(student.ToStudentDto(), "Student created")
            );
        }
    }
}