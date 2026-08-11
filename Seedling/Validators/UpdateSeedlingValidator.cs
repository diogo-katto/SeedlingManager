using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Seedling.Dtos;


namespace SeedlingValidators
{
    public class UpdateSeedlingValidators
    {
        public bool Validate(UpdateSeedlingRequest dto, out List<string> errors)
        {
            errors = new List<string>();
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                errors.Add("O nome não pode ser vazio: ");
            }
            return errors.Count == 0;
        }
    }
}