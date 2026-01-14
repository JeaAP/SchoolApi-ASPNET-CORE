using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.repository.IRepository
{
    public interface IUserRepository
    {
        public Task<List<User>> GetAllUsersAsync();
        public Task<User?> GetUserByIdAsync(int id);
        public Task<User> CreateUserAsync(User user);
        public Task<User?> UpdateUserAsync(int id, User user);
        public Task<bool> DeleteUserAsync(int id);    }
}