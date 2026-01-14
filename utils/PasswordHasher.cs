using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using SchoolAPI.Interface;
using SchoolAPI.model;

namespace SchoolAPI.utils
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(null, password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(null, hashedPassword, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}

// public class PasswordHasher : IPasswordHasher
// {
//     private readonly HashAlgorithmName _hashAlgorithmName = HashAlgorithmName.SHA512;

//     private const int _saltSize = 16;
//     private const int _halfSize = 32;
//     private const int _iterations = 1000000;

//     public string HashPassword(string password)
//     {
//         var salt = RandomNumberGenerator.GetBytes(_saltSize);
//         var hash = GenerateHash(password, salt);

//         return Convert.ToBase64String(salt) + ";" + Convert.ToBase64String(hash);
//     }

//     public bool VerifyPassword(string password, string hashedPassword)
//     {
//         string[] hashParts = hashedPassword.Split(";");

//         byte[] salt = Convert.FromBase64String(hashParts[0]);
//         byte[] hash = Convert.FromBase64String(hashParts[1]);

//         byte[] hashToCheck = GenerateHash(password, salt);

//         return CryptographicOperations.FixedTimeEquals(hash, hashToCheck);
//     }

//     public byte[] GenerateHash(string password, byte[] salt)
//     {
//         return Rfc2898DeriveBytes.Pbkdf2(password, salt, _iterations, _hashAlgorithmName, _halfSize);
//     }
// }