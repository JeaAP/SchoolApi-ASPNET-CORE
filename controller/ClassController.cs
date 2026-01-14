using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs.Class;
using SchoolAPI.DTOs.Student;
using SchoolAPI.Interface;
using SchoolAPI.mapper;
using SchoolAPI.utils;

namespace SchoolAPI.controller
{
    [ApiController]
    [Route("api/class")]
    public class ClassController : ControllerBase
    {
        private readonly IClassRepository _repository;

        public ClassController(IClassRepository classRepository)
        {
            this._repository = classRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClasses()
        {
            var classes = await _repository.GetAllClasses();
            if (classes == null)
                return Ok(ResponseHandler.Fail<List<ClassDTO>>("Classes not found"));

            var classesDto = classes.Select(x => x.ToClassDto()).ToList();
            return Ok(ResponseHandler.Success(classesDto, "All classes list"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassById(int id)
        {
            var classes = await _repository.GetAllClassesById(id);
            if (classes == null)
                return NotFound(ResponseHandler.Fail<ClassDTO>($"Class with id {id} not found"));

            var classesDto = classes.ToClassDto();
            return Ok(ResponseHandler.Success<ClassDTO>(classesDto, $"Class with id {id} found"));
        }

        [HttpPost]
        public async Task<IActionResult> CreateClass([FromBody] CreateRequestClassDTO dto)
        {
            var classes = dto.ToClassRequestDto();
            var classesDto = await _repository.CreateAllClasses(classes);
            if (classesDto == null)
                return BadRequest(ResponseHandler.Fail<ClassDTO>("Class not created"));

            return CreatedAtAction(
                nameof(GetClassById),
                new { id = classesDto.Id },
                ResponseHandler.Success<ClassDTO>(
                    classesDto.ToClassDto(),
                    "Class created"
                    )
                );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClass(int id, [FromBody] CreateRequestClassDTO dto)
        {
            var classes = dto.ToClassRequestDto();
            var classesDto = await _repository.UpdateAllClasses(id, classes);
            if (classesDto == null)
                return NotFound(ResponseHandler.Fail<ClassDTO>($"Class with id {id} not found"));

            return CreatedAtAction(
                nameof(GetClassById),
                new { id = classesDto.Id },
                ResponseHandler.Success<ClassDTO>(
                    classesDto.ToClassDto(),
                    $"Class with id {id} updated"
                    )
                );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var classes = await _repository.DeleteAllClasses(id);
            if (classes == false)
                return NotFound(ResponseHandler.Fail<ClassDTO>($"Class with id {id} not found"));

            return Ok(ResponseHandler.Success<ClassDTO>(null, $"Class with id {id} deleted"));
        }
    }
}