using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs.Student_Profile;
using SchoolAPI.Interface;
using SchoolAPI.mapper;
using SchoolAPI.model;
using SchoolAPI.utils;

namespace SchoolAPI.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentProfileController : ControllerBase
    {
        private readonly IStudentProfileRepository _repository;

        public StudentProfileController(IStudentProfileRepository repository)
        {
            this._repository = repository;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentProfileById(int id)
        {
            var studentsProfile = await _repository.GetStudentProfileByIdAsync(id);
            if (studentsProfile == null)
                return NotFound(ResponseHandler.Fail<StudentProfileDTO>($"Student with id {id} not found"));

            var studentProfileDto = studentsProfile.ToStudentProfileDto();
            return Ok(ResponseHandler.Success(studentProfileDto, $"Student with id {id} found"));

        }

        [HttpGet("studentId/{id}")]
        public async Task<IActionResult> GetStudentProfileByStudentId(int id)
        {
            var studentsProfile = await _repository.GetStudentProfileByStudentIdAsync(id);
            if (studentsProfile == null)
                return NotFound(ResponseHandler.Fail<StudentProfileDTO>($"Student with id {id} not found"));

            var studentProfileDto = studentsProfile.ToStudentProfileDto();
            return Ok(ResponseHandler.Success(studentProfileDto, $"Student with id {id} found"));
        }

        [HttpPost("studentId/{id}")]
        public async Task<IActionResult> CreateStudentProfile(int student_id, [FromBody] CreateRequestStudentProfileDTO dto)
        {
            var newStudentProfile = dto.ToStudentProfileCreateRequest();

            var studentsProfile = await _repository.CreateStudentProfileAsync(student_id, newStudentProfile);
            if (studentsProfile == null)
                return Conflict(ResponseHandler.Fail<StudentProfileDTO>("Student Number already exist"));

            var studentProfileDto = studentsProfile.ToStudentProfileDto();
            return CreatedAtAction(
                nameof(GetStudentProfileById),
                new { id = studentsProfile.Id },
                ResponseHandler.Success(studentProfileDto, "Student created")
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentProfile(int id, [FromBody] CreateRequestStudentProfileDTO dto)
        {
            var studentProfile = dto.ToStudentProfileCreateRequest();
            var studentProfileDto = await _repository.UpdateStudentProfileAsync(id, studentProfile);
            if (studentProfileDto == null)
                return NotFound(ResponseHandler.Fail<StudentProfileDTO>($"Student with id {id} not found"));

            return CreatedAtAction(
                nameof(GetStudentProfileById),
                new { id = studentProfileDto.Id },
                ResponseHandler.Success(studentProfileDto.ToStudentProfileDto(), $"Student with id {id} updated")
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentProfileByStudentId(int id)
        {
            var studentProfile = await _repository.DeleteStudentProfileByStudentIdAsync(id);
            if (studentProfile == false)
                return NotFound(ResponseHandler.Fail<StudentProfileDTO>($"Student with id {id} not found"));

            return Ok(ResponseHandler.Success<StudentProfileDTO>(null, $"Student with id {id} deleted"));
        }
    }
}