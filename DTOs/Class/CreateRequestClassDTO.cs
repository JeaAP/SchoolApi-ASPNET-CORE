using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.DTOs.Student
{
    public class CreateRequestClassDTO
    {
        public required string ClassName { get; set; }
    }
}