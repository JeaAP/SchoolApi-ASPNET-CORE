using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.DTOs.Student_Profile;
using SchoolAPI.model;

namespace SchoolAPI.mapper
{
    public static class StudentProfileMapper
    {
        public static StudentProfileDTO ToStudentProfileDto(this Student_Profile studentProfile)
        {
            return new StudentProfileDTO
            {
                Id = studentProfile.Id,
                StudentId = studentProfile.StudentId,
                Address = studentProfile.Address,
                DateOfBirth = studentProfile.DateOfBirth,
                PhoneNumber = studentProfile.PhoneNumber,
            };
        }

        public static Student_Profile ToStudentProfileCreateRequest(this CreateRequestStudentProfileDTO studentProfile)
        {
            return new Student_Profile
            {
                StudentId = studentProfile.StudentId,
                Address = studentProfile.Address,
                DateOfBirth = studentProfile.DateOfBirth,
                PhoneNumber = studentProfile.PhoneNumber,
            };
        }
    }
}