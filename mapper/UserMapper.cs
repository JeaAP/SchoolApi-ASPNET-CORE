using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.DTOs.User;
using SchoolAPI.model;

namespace SchoolAPI.mapper
{
    public static class UserMapper
    {
        public static UserDTO ToUserDto(this User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                RoleId = user.RoleId,
                Email = user.Email,
                // Password = user.Password,
                // Role = user.Role
            };
        }

        public static User ToUserCreateRequest(this CreateRequestUserDTO user)
        {
            return new User
            {
                Email = user.Email,
                Password = user.Password,
                RoleId = user.RoleId < 0 ? user.RoleId : 3,
            };
        }
    }
}