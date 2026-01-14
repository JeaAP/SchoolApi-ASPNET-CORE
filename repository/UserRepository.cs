using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolAPI.data;
using SchoolAPI.model;

namespace SchoolAPI.repository.IRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.users.Include(x => x.Role).ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = await _context.users.Include(x => x.Role).FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
                return null;

            return user;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            var existUser = await _context.users.FirstOrDefaultAsync(x => x.Email == user.Email);
            if (existUser != null)
                return null!;

            await _context.users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User?> UpdateUserAsync(int id, User user)
        {
            var existUser = await _context.users.FindAsync(id);
            if (existUser == null)
                return null;

            _context.users.Update(existUser);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var existUser = await _context.users.FindAsync(id);
            if (existUser == null)
                return false;

            _context.users.Remove(existUser);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}