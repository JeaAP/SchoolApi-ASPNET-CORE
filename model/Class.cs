using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.model
{
    public class Class
    {
        public int Id { get; set; }
        public required string ClassName { get; set; }

        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}