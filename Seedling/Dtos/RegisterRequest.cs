using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Seedling.Dtos
{
    public class RegisterRequest
    {
        [Required]
        public string Username{get;set;} = "";
        [Required]
        public string HarshPassword{get;set;} = "";
        [Required]
        public string Email{get;set;} = "";
    }
}