using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Seedling.Dtos
{
    public class LoginRequest
    {
        string Email {get;set;} = "";
        string HarshPassword{get;set;} = "";
    }
}