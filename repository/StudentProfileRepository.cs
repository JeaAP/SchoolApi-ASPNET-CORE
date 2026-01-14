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
    public class StudentProfileRepository : IStudentProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentProfileRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Student_Profile?> GetStudentProfileByIdAsync(int id)
        {
            var studentProfileExist = await _context.student_profiles.FindAsync(id);
            if (studentProfileExist == null)
                return null;

            return await _context.student_profiles.Include(x => x.Student).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Student_Profile?> GetStudentProfileByStudentIdAsync(int id)
        {
            var studentProfileExist = await _context.student_profiles.FirstOrDefaultAsync(x => x.StudentId == id);
            if (studentProfileExist == null)
                return null;

            return await _context.student_profiles.Include(x => x.Student).FirstOrDefaultAsync(x => x.StudentId == id);
        }
        public async Task<Student_Profile?> CreateStudentProfileAsync(int student_id, Student_Profile studentProfile)
        {
            var existStudentProfile = await _context.student_profiles.FirstOrDefaultAsync(x => x.StudentId == student_id);
            if (existStudentProfile != null)
                return null!;

            await _context.student_profiles.AddAsync(studentProfile);
            await _context.SaveChangesAsync();

            return studentProfile;
        }
        public async Task<Student_Profile?> UpdateStudentProfileAsync(int id, Student_Profile studentProfile)
        {
            var studentProfileExist = await _context.student_profiles.FirstOrDefaultAsync(x => x.Id == id);
            if (studentProfileExist == null)
                return null;

            studentProfileExist.StudentId = studentProfile.StudentId;
            studentProfileExist.Address = studentProfile.Address;
            studentProfileExist.DateOfBirth = studentProfile.DateOfBirth;
            studentProfileExist.PhoneNumber = studentProfile.PhoneNumber;

            await _context.SaveChangesAsync();
            return studentProfileExist;
        }
        public async Task<bool> DeleteStudentProfileByStudentIdAsync(int id)
        {
            var studentProfileExist = await _context.student_profiles.FirstOrDefaultAsync(x => x.StudentId == id);
            if (studentProfileExist == null)
                return false;

            _context.student_profiles.Remove(studentProfileExist);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}