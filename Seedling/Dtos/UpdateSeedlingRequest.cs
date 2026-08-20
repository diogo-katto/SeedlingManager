using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Seedling.Dtos
{
    public record UpdateSeedlingRequest
   (
        int PlantingDay,
        decimal Price,
        string Name,
        DateTime? GerminationDay
   );
}