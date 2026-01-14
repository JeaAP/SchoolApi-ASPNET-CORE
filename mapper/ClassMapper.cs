using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolAPI.DTOs.Class;
using SchoolAPI.DTOs.Student;
using SchoolAPI.model;

namespace SchoolAPI.mapper
{
    public static class ClassMapper
    {
        public static ClassDTO ToClassDto(this Class @class)
        {
            return new ClassDTO
            {
                Id = @class.Id,
                ClassName = @class.ClassName,
            };
        }

        public static Class ToClassRequestDto(this CreateRequestClassDTO @class)
        {
            return new Class
            {
                ClassName = @class.ClassName,
            };
        }
    }
}