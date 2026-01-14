using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs.Auth;
using SchoolAPI.DTOs.User;
using SchoolAPI.Interface;
using SchoolAPI.mapper;
using SchoolAPI.model;
using SchoolAPI.utils;

namespace SchoolAPI.controller
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly IJwtService _jwtService;

        public AuthController(IAuthRepository authRepository, IJwtService jwtService)
        {
            this._authRepository = authRepository;
            this._jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateRequestUserDTO dto)
        {
            var newUser = dto.ToUserCreateRequest();

            var user = await _authRepository.Register(newUser);
            if (user == null)
                return Conflict(ResponseHandler.Fail<UserDTO>("Email already exist"));

            var response = UserMapper.ToUserDto(user);

            return Ok(ResponseHandler.Success(response, "User created"));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
        {
            var user = await _authRepository.Login(dto.Email, dto.Password);
            if (user == null)
                return NotFound(ResponseHandler.Fail<UserDTO>("User not found"));

            var token = _jwtService.GenerateToken(user);

            var response = new AuthResponseDto
            {
                Token = token
            };

            return Ok(ResponseHandler.Success(response, "User logged in"));
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized(ResponseHandler.Fail<UserDTO>($"Invalid token"));

            var userId = int.Parse(userIdClaim.Value);

            var user = await _authRepository.GetUserByIdAsync(userId);
            if (user == null)
                return NotFound(ResponseHandler.Fail<UserDTO>("User not found with id " + userId));

            return Ok(ResponseHandler.Success(UserMapper.ToUserDto(user), "User found"));
        }
    }
}