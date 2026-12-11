using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Seedling.Data;
using Seedling.Services.Interfaces;
using Seedling.Dtos;

namespace Seedling.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public Task<UserResponse> RegisterAsync(RegisterRequest request)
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
        }
    }
}