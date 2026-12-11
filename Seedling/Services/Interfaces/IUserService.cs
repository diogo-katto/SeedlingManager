using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Seedling.Dtos;
using Seedling.Data;

namespace Seedling.Services.Interfaces
{
    public interface IUserService
    {
      public Task<UserResponse> RegisterAsync(RegisterRequest request);
   
    }
}