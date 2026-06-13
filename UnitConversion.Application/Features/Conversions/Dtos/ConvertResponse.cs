using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversion.Application.Features.Conversions.Dtos
{
    public class ConvertResponse
    {
        public double OriginalValue { get; set; }

        public string From { get; set; } = string.Empty;

        public string To { get; set; } = string.Empty;

        public double ConvertedValue { get; set; }
    }
}
