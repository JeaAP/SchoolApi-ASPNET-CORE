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
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public AuthRepository(ApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            this._context = context;
            this._passwordHasher = passwordHasher;
        }

        public async Task<User> Register(User user)
        {
            var newUser = new User
            {
                RoleId = user.RoleId > 0 ? user.RoleId : 3,
                Email = user.Email,
                Password = _passwordHasher.HashPassword(user.Password)
            };

            var existUser = await GetUserByEmail(user.Email);
            if (existUser != null)
                return null!;

            await _context.users.AddAsync(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task<User> Login(string email, string password)
        {
            var user = await GetUserByEmail(email);
            if (user == null)
                return null!;

            if (_passwordHasher.VerifyPassword(password, user.Password))
                return user;

            return null!;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            var user = await _context.users.Include(x => x.Role).FirstOrDefaultAsync(x => x.Email == email);
            if (user == null)
                return null;

            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = await _context.users.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (user == null)
                return null;

            return user;
        }
    }
}