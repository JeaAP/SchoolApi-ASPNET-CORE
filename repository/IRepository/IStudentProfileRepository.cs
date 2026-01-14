using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.Interface
{
    public interface IStudentProfileRepository
    {
        public Task<Student_Profile?> GetStudentProfileByIdAsync(int id);
        public Task<Student_Profile?> GetStudentProfileByStudentIdAsync(int id);
        public Task<Student_Profile?> CreateStudentProfileAsync(int student_id, Student_Profile studentProfile);
        public Task<Student_Profile?> UpdateStudentProfileAsync(int id, Student_Profile studentProfile);
        public Task<bool> DeleteStudentProfileByStudentIdAsync(int id);
    }
}