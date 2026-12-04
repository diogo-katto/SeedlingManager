using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Seedling.Dtos;

namespace Seedling.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request){
             throw new NotImplementedException();
        }
    }
}