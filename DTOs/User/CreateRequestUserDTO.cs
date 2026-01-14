using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.DTOs.User
{
    public class CreateRequestUserDTO
    {
        public required int RoleId { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}