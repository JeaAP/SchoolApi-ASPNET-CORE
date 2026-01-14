using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs.User;
using SchoolAPI.mapper;
using SchoolAPI.model;
using SchoolAPI.repository.IRepository;
using SchoolAPI.utils;

namespace SchoolAPI.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public UserController(IUserRepository repository)
        {
            this._repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _repository.GetAllUsersAsync();
            if (users == null)
                return Ok(ResponseHandler.Fail<List<UserDTO>>("Users not found"));

            var UserDto = users.Select(s => s.ToUserDto()).ToList();
            return Ok(ResponseHandler.Success(UserDto, "All users list"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _repository.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(ResponseHandler.Fail<UserDTO>($"User with id {id} not found"));

            return Ok(ResponseHandler.Success(user.ToUserDto(), $"User with id {id} found"));
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateRequestUserDTO dto)
        {
            var newUser = dto.ToUserCreateRequest();

            var user = await _repository.CreateUserAsync(newUser);
            if (user == null)
                return Conflict(ResponseHandler.Fail<UserDTO>("Email already exist"));

            var response = UserMapper.ToUserDto(user);
            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.Id },
                ResponseHandler.Success(response, "User created")
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] CreateRequestUserDTO dto)
        {
            var user = dto.ToUserCreateRequest();
            var userDto = await _repository.UpdateUserAsync(id, user);
            if (userDto == null)
                return NotFound(ResponseHandler.Fail<UserDTO>($"User with id {id} not found"));

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = userDto.Id },
                ResponseHandler.Success(userDto.ToUserDto(), $"User with id {id} updated")
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _repository.DeleteUserAsync(id);
            if (user == false)
                return NotFound(ResponseHandler.Fail<UserDTO>($"User with id {id} not found"));

            return Ok(ResponseHandler.Success<UserDTO>(null, $"User with id {id} deleted"));
        }
    }
}