using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Seedling.Dtos
{
    public class UserResponse
    {
        public int Id{get;set;}
        public string Username{get;set;} = "";
        public string Email{get;set;} = "";
    }
}