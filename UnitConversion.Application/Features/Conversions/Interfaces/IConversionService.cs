using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitConversion.Application.Common;
using UnitConversion.Application.Features.Conversions.Dtos;

namespace UnitConversion.Application.Features.Conversions.Interfaces
{
    public interface IConversionService
    {
        Result<ConvertResponse> Convert(ConvertRequest request);
    }
}
