using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.DTOs.Student
{
    public class CreateRequestStudentDTO
    {
        public int ClassId { get; set; }
        public required string FirstName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public required string StudentNumber { get; set; }
    }
}