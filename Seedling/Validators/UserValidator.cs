using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Identity.Data;
using Seedling.Dtos;


namespace Seedling.Validators
{
    public class UserValidator : AbstractValidator<Seedling.Dtos.RegisterRequest>
    {
        public UserValidator()
        {
            RuleFor(x=> x.Username)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(30);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.HarshPassword)
                .NotEmpty()
                .MinimumLength(4)
                .MaximumLength(30);    
        }
    }
}