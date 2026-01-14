using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.Interface
{
    public interface IStudentRepository
    {
        public Task<List<Student>> GetStudentsAsync();
        public Task<Student?> GetStudentByIdAsync(int id);
        public Task<Student> CreateStudentAsync(Student student);
        public Task<Student?> UpdateStudentAsync(int id, Student student);
        public Task<bool> DeleteStudentAsync(int id);
        
        public Task<List<Student>> GetStudentsByClassIdAsync(int id);
        public Task<Student?> GetStudentByNumberAsync(string studentNumber);
        public Task<Student> CreateStudentWithProfileAsync(Student student, Student_Profile student_Profile);
    }
}