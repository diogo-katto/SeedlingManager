using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Seedling.Data;
using Seedling.Services.Interfaces;
using Seedling.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Seedling.Models;
using Microsoft.Identity.Client;

namespace Seedling.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User>_passwordHarsher = new();

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserResponse> RegisterAsync(RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Username))
            {
                throw new ArgumentException("o nome é orbrigatório!");
            }
            if (string.IsNullOrEmpty(request.Email))
            {
                throw new ArgumentException("O email é obrigatório!");
            }
            if (request.HarshPassword.Length < 8)
            {
                throw new ArgumentException("A senha deve ter no mínimo 8 caracteres!");
            }
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();
            if(await _context.Users.AnyAsync(u => u.Email == normalizedEmail))
            {
                throw new ArgumentException("Já existe um usuário com esse email!");
            } 
           var user = new User
           {
               Username = request.Username.Trim(),
               Email = normalizedEmail
           };
           user.HarshPassword = _passwordHarsher.HashPassword(user, request.HarshPassword);
           _context.Users.Add(user);
           await _context.SaveChangesAsync();
           return new UserResponse
           {
               Id = user.Id,
               Email= user.Email,
               Username = user.Username
           };
        }
    }
}