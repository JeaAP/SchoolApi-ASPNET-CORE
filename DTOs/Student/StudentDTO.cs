using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.DTOs.Class;
using SchoolAPI.DTOs.Student_Profile;

namespace SchoolAPI.DTOs.Student
{
    public class StudentDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public required string FirstName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public required string StudentNumber { get; set; }

        public required ClassDTO Class { get; set; }
        public StudentProfileDTO? Student_Profile { get; set; }
    }
}