using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.model
{
    public class User
    {
        public int Id { get; set; }
        public required int RoleId { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }

        public virtual Role Role { get; set; } = null!;
    }
}