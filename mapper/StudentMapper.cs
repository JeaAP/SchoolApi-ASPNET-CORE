using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.DTOs.Student;
using SchoolAPI.model;

namespace SchoolAPI.mapper
{
    public static class StudentMapper
    {
        public static StudentDTO ToStudentDto(this Student student)
        {
            return new StudentDTO
            {
                Id = student.Id,
                ClassId = student.ClassId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                StudentNumber = student.StudentNumber,

                Class = student.Class.ToClassDto(),
                Student_Profile = student.Student_Profile?.ToStudentProfileDto()
            };
        }

        public static Student ToStudentCreateRequest(this CreateRequestStudentDTO student)
        {
            return new Student
            {
                ClassId = student.ClassId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                StudentNumber = student.StudentNumber,
            };
        }
    }
}