using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.Interface
{
    public interface IAuthRepository
    {
        public record Request(string email, string password);

        public Task<User> Register(User user);
        public Task<User> Login(string email, string password);
        public Task<User?> GetUserByEmail(string email);
        public Task<User?> GetUserByIdAsync(int id);
    }
}