using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.model;

namespace SchoolAPI.Interface
{
    public interface IClassRepository
    {
        public Task<List<Class>> GetAllClasses();
        public Task<Class?> GetAllClassesById(int id);
        public Task<Class> CreateAllClasses(Class @class);
        public Task<Class?> UpdateAllClasses(int id, Class @class);
        public Task<bool> DeleteAllClasses(int id);
    }
}