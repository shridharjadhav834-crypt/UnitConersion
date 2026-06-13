using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitConversion.Application.Common;
using UnitConversion.Application.Features.Conversions.Dtos;
using UnitConversion.Application.Features.Conversions.Interfaces;
using UnitConversion.Application.Interfaces;

namespace UnitConversion.Application.Features.Conversions.Services
{
    public class ConversionService : IConversionService
    {
        private readonly IUnitRegistry _registry;

        public ConversionService(IUnitRegistry registry)
        {
            _registry = registry;
        }

        public Result<ConvertResponse> Convert(ConvertRequest request)
        {
            var sourceUnit = _registry.GetUnit(request.From);
            var targetUnit = _registry.GetUnit(request.To);

            if (sourceUnit is null)
                return Result<ConvertResponse>.Failure(
                    $"Unknown unit '{request.From}'");

            if (targetUnit is null)
                return Result<ConvertResponse>.Failure(
                    $"Unknown unit '{request.To}'");

            if (sourceUnit.Category != targetUnit.Category)
                return Result<ConvertResponse>.Failure(
                    "Units belong to different categories.");

            var baseValue =
                sourceUnit.ToBase(request.Value);

            var convertedValue =
                targetUnit.FromBase(baseValue);

            return Result<ConvertResponse>.Success(
                new ConvertResponse
                {
                    OriginalValue = request.Value,
                    From = request.From,
                    To = request.To,
                    ConvertedValue = convertedValue
                },
                "Conversion successful");
        }
    }
}
