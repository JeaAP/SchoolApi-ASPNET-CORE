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
    public class ClassRepository : IClassRepository
    {
        private readonly ApplicationDbContext _context;

        public ClassRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<List<Class>> GetAllClasses()
        {
            return await _context.classes.ToListAsync();
        }

        public async Task<Class?> GetAllClassesById(int id)
        {
            var existClasses = await _context.classes.FindAsync(id);
            if (existClasses == null)
                return null;

            return existClasses;
        }

        public async Task<Class> CreateAllClasses(Class @class)
        {
            await _context.classes.AddAsync(@class);
            await _context.SaveChangesAsync();

            return @class;
        }

        public async Task<Class?> UpdateAllClasses(int id, Class @class)
        {
            var existClasses = await _context.classes.FindAsync(id);
            if (existClasses == null)
                return null;

            existClasses.ClassName = @class.ClassName;

            await _context.SaveChangesAsync();
            return existClasses;
        }

        public async Task<bool> DeleteAllClasses(int id)
        {
            var existClasses = await _context.classes.FindAsync(id);
            if (existClasses == null)
                return false;

            _context.classes.Remove(existClasses);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}