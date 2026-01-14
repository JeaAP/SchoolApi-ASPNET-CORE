using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.model
{
    public class Student
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public required string FirstName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public required string StudentNumber { get; set; }

        public virtual Class Class { get; set; } = null!;
        public virtual Student_Profile? Student_Profile { get; set; }
    }
}