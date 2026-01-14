using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.DTOs.Class
{
    public class ClassDTO
    {
        public int Id { get; set; }
        public required string ClassName { get; set; }
    }
}