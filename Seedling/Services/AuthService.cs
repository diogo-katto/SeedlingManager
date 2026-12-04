using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Seedling.Data;
using Seedling.Services.Interfaces;
using Seedling.Models;
using Seedling.Dtos;

namespace Seedling.Services
{
    public class AuthService: IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(
            AppDbContext context,
            IJwtTokenService JwtTokenService
        )
        {
            _context =context;
            _jwtTokenService = JwtTokenService;
        }
    }
}