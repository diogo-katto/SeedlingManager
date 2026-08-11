using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Seedling.Models
{
    public class SeedlingRecord
    {
        public string ? Name {get ; set;}
        public DateTime ? GerminationDay{get ; set;}
        public int ? PlantingDay{get;set;}
        public double Price{get ; set;}
        public int Id{get;set;}
    }
}