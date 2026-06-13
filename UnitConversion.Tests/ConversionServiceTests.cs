using UnitConversion.Application.Features.Conversions.Dtos;
using UnitConversion.Application.Features.Conversions.Services;
using UnitConversion.Infrastructure.Registries;

namespace UnitConversion.Tests;

public class ConversionServiceTests
{
    private readonly ConversionService _service;

    public ConversionServiceTests()
    {
        _service = new ConversionService(
            new HardcodedUnitRegistry());
    }

    [Fact]
    public void Convert_Meter_To_Feet_Should_Return_Correct_Value()
    {
        var request = new ConvertRequest
        {
            Value = 10,
            From = "m",
            To = "ft"
        };

        var result = _service.Convert(request);

        Assert.InRange(
            result.Data!.ConvertedValue,
            32.8083,
            32.8085);
    }

    [Fact]
    public void Convert_Feet_To_Meter_Should_Return_Correct_Value()
    {
        var request = new ConvertRequest
        {
            Value = 32.8084,
            From = "ft",
            To = "m"
        };

        var result = _service.Convert(request);

        Assert.InRange(
            result.Data!.ConvertedValue,
            9.99,
            10.01);
    }

    [Fact]
    public void Convert_Celsius_To_Fahrenheit_Should_Return_212()
    {
        var request = new ConvertRequest
        {
            Value = 100,
            From = "c",
            To = "f"
        };

        var result = _service.Convert(request);

        Assert.Equal(212, result.Data!.ConvertedValue);
    }

    [Fact]
    public void Convert_Fahrenheit_To_Celsius_Should_Return_Zero()
    {
        var request = new ConvertRequest
        {
            Value = 32,
            From = "f",
            To = "c"
        };

        var result = _service.Convert(request);

        Assert.Equal(0, result.Data!.ConvertedValue);
    }

    [Fact]
    public void Convert_Kg_To_Lb_Should_Return_Correct_Value()
    {
        var request = new ConvertRequest
        {
            Value = 1,
            From = "kg",
            To = "lb"
        };

        var result = _service.Convert(request);

        Assert.InRange(
            result.Data!.ConvertedValue,
            2.2045,
            2.2047);
    }

    [Fact]
    public void Convert_Lb_To_Kg_Should_Return_Correct_Value()
    {
        var request = new ConvertRequest
        {
            Value = 2.20462,
            From = "lb",
            To = "kg"
        };

        var result = _service.Convert(request);

        Assert.InRange(
            result.Data!.ConvertedValue,
            0.99,
            1.01);
    }

    [Fact]
    public void Convert_With_Unknown_Source_Unit_Should_Return_Failure()
    {
        var request = new ConvertRequest
        {
            Value = 10,
            From = "xyz",
            To = "m"
        };

        var result = _service.Convert(request);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void Convert_With_Unknown_Target_Unit_Should_Return_Failure()
    {
        var request = new ConvertRequest
        {
            Value = 10,
            From = "m",
            To = "xyz"
        };

        var result = _service.Convert(request);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void Convert_Between_Different_Categories_Should_Return_Failure()
    {
        var request = new ConvertRequest
        {
            Value = 10,
            From = "kg",
            To = "m"
        };

        var result = _service.Convert(request);

        Assert.False(result.Succeeded);
    }
}