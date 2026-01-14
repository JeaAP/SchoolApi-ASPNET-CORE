using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.Interface
{
    public interface IJwtService
    {
        public string GenerateToken(User user);
    }
}