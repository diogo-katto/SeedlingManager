using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Seedling.Dtos
{
    public record CreateSeedlingRequest
    (
        string Name,
        int PlantingDay,
        DateTime? GerminationDay
    );
}