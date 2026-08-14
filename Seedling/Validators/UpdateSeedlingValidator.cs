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
            if(dto.Price <= 0)
            {
                errors.Add("O preço deve ser maior do que 0 ");
            }
            if(dto.PlantingDay < 1 || dto.PlantingDay > 31)
            {
                errors.Add("O dia de plantio deve ser um dia entre 1 e 31 ");
            }
            {
                errors.Add("O dia do plantio");
            }
            return errors.Count == 0;
        }
    }
}