using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolAPI.data;
using SchoolAPI.Interface;
using SchoolAPI.model;

namespace SchoolAPI.repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _context.students.Include(x => x.Class).Include(x => x.Student_Profile).ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            var student = await _context.students.Include(x => x.Class).Include(x => x.Student_Profile).FirstOrDefaultAsync(x => x.Id == id);
            if (student == null)
                return null;

            return student;
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            var existStudent = await GetStudentByNumberAsync(student.StudentNumber);
            if (existStudent != null)
                return null!;

            await _context.students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<Student?> UpdateStudentAsync(int id, Student student)
        {
            var existStudent = await _context.students.FindAsync(id);
            if (existStudent == null)
                return null;

            existStudent.FirstName = student.FirstName;
            existStudent.LastName = student.LastName;
            existStudent.StudentNumber = student.StudentNumber;
            existStudent.ClassId = student.ClassId;

            await _context.SaveChangesAsync();
            return existStudent;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var existStudent = await _context.students.FindAsync(id);
            if (existStudent == null)
                return false;

            _context.students.Remove(existStudent);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Student>> GetStudentsByClassIdAsync(int id)
        {
            return await _context.students.Include(x => x.Class).Include(x => x.Student_Profile).Where(s => s.ClassId == id).ToListAsync();
        }

        public async Task<Student?> GetStudentByNumberAsync(string studentNumber)
        {
            var user = await _context.students.Include(x => x.Class).Include(x => x.Student_Profile).FirstOrDefaultAsync(s => s.StudentNumber == studentNumber);
            if (user == null)
                return null;

            return user;
        }

        public async Task<Student> CreateStudentWithProfileAsync(Student student, Student_Profile student_Profile)
        {
            var existStudent = await GetStudentByNumberAsync(student.StudentNumber);
            if (existStudent != null)
                return null!;

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var newStudent = await _context.students.AddAsync(student);
                await _context.SaveChangesAsync();

                student_Profile.StudentId = newStudent.Entity.Id;
                await _context.student_profiles.AddAsync(student_Profile);
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return newStudent.Entity;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception(ex.Message.ToString());
            }
        }
    }
}