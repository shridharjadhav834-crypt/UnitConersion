using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Entities
{
    public sealed class UnitDefinition
    {
        public string Symbol { get; init; } = string.Empty;

        public UnitCategory Category { get; init; }

        public Func<double, double> ToBase { get; init; } = default!;

        public Func<double, double> FromBase { get; init; } = default!;
    }
}
