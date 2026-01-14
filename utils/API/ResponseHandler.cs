using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolAPI.utils
{
    public static class ResponseHandler
    {
        public static ApiResponse<T> Success<T>(T? data, string message)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message ?? null,
                Data = data ?? default
            };
        }

        public static ApiResponse<T>? Fail<T>(string message)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message ?? null,
                Data = default
            };
        }
    }
}