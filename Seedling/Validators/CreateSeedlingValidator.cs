using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Seedling.Dtos;

namespace Seedling.Validators
{
    public class CreateSeedlingValidator
    {
        public bool Validate(CreateSeedlingRequest dto, out List<string>errors)
        {
            errors = new List<string>();
            if (String.IsNullOrWhiteSpace(dto.Name))
            {
                errors.Add("O nome não pode ser vazio ");
            }
            if(dto.Price <= 0)
            {
                errors.Add("O preço deve ser maior do que zero ");
            }
            if(dto.PlantingDay < 1 || dto.PlantingDay > 31)
            {
                errors.Add("O dia de plantio deve ser um dia entre 1 e 31 ");
            }
            return errors.Count == 0;
        }
    }
}