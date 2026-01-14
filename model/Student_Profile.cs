using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.model
{
    public class Student_Profile
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public virtual Student Student { get; set; } = null!;
    }
}