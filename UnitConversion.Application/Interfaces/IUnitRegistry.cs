using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitConversion.Domain.Entities;

namespace UnitConversion.Application.Interfaces
{
    public interface IUnitRegistry { UnitDefinition? GetUnit(string symbol); }
}
