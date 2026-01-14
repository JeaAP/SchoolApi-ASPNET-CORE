using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.DTOs.User
{
    public class UserDTO
    {
        public int Id { get; set; }
        public required int RoleId { get; set; }
        public required string Email { get; set; }
        // public required string Password { get; set; }

        // public required Role Role { get; set; }
    }
}