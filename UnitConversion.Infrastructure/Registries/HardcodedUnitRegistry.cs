using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Infrastructure.Registries
{
    public class HardcodedUnitRegistry : IUnitRegistry
    {
        private readonly Dictionary<string, UnitDefinition> _units;

        public HardcodedUnitRegistry()
        {
            _units = new Dictionary<string, UnitDefinition>(
                StringComparer.OrdinalIgnoreCase)
            {
                // Length

                ["m"] = new()
                {
                    Symbol = "m",
                    Category = UnitCategory.Length,
                    ToBase = x => x,
                    FromBase = x => x
                },

                ["ft"] = new()
                {
                    Symbol = "ft",
                    Category = UnitCategory.Length,
                    ToBase = x => x * 0.3048,
                    FromBase = x => x / 0.3048
                },

                ["km"] = new()
                {
                    Symbol = "km",
                    Category = UnitCategory.Length,
                    ToBase = x => x * 1000,
                    FromBase = x => x / 1000
                },

                // Mass

                ["kg"] = new()
                {
                    Symbol = "kg",
                    Category = UnitCategory.Mass,
                    ToBase = x => x,
                    FromBase = x => x
                },

                ["lb"] = new()
                {
                    Symbol = "lb",
                    Category = UnitCategory.Mass,
                    ToBase = x => x * 0.45359237,
                    FromBase = x => x / 0.45359237
                },

                // Temperature

                ["c"] = new()
                {
                    Symbol = "c",
                    Category = UnitCategory.Temperature,
                    ToBase = x => x,
                    FromBase = x => x
                },

                ["f"] = new()
                {
                    Symbol = "f",
                    Category = UnitCategory.Temperature,
                    ToBase = x => (x - 32) * 5 / 9,
                    FromBase = x => (x * 9 / 5) + 32
                }
            };
        }

        public UnitDefinition? GetUnit(string symbol)
        {
            _units.TryGetValue(symbol, out var unit);
            return unit;
        }
    }
}
