using UnitConverter.Constants;
using UnitConverter.Exceptions;
using UnitConverter.Strategies.Interfaces;

namespace UnitConverter.Strategies.Implementations;

public class TemperatureConverter : IUnitConverter
{
    public string Category => ConversionCategories.Temperature;

    public double Convert(string fromUnit, string toUnit, double value)
    {
        double celsius = fromUnit.ToLower() switch
        {
            "celsius" => value,
            "fahrenheit" => (value - 32) * 5 / 9,
            "kelvin" => value - 273.15,
            _ => throw new InvalidConversionException("Unsupported temperature unit.")
        };

        return toUnit.ToLower() switch
        {
            "celsius" => celsius,
            "fahrenheit" => celsius * 9 / 5 + 32,
            "kelvin" => celsius + 273.15,
            _ => throw new InvalidConversionException("Unsupported temperature unit.")
        };
    }
}