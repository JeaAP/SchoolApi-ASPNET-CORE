using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.model
{
    public class Role
    {
        public int Id { get; set; }
        public required string RoleName { get; set; }

        public ICollection<User> user { get; set; } = new List<User>();
    }
}
