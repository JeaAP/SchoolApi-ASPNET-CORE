using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.DTOs.Student;

namespace SchoolAPI.DTOs.Student_Profile
{
    public class CreateRequestStudentDWithProfileDTO
    {
        public CreateRequestStudentDTO Student { get; set; } = null!;
        public CreateRequestStudentProfileDTO StudentProfile { get; set; } = null!;
    }
}