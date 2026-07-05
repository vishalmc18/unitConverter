using UnitConverter.Constants;
using UnitConverter.Exceptions;
using UnitConverter.Strategies.Interfaces;

namespace UnitConverter.Strategies.Implementations;

public class WeightConverter : IUnitConverter
{
    public string Category => ConversionCategories.Weight;

    private static readonly Dictionary<string, double> WeightFactors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { WeightUnits.Kilogram,1 },
            { WeightUnits.Gram,0.001 },
            { WeightUnits.Pound,0.45359237 }
        };

    public double Convert(string fromUnit, string toUnit, double value)
    {
        if (!WeightFactors.ContainsKey(fromUnit))
            throw new InvalidConversionException($"Unsupported weight unit: {fromUnit}");

        if (!WeightFactors.ContainsKey(toUnit))
            throw new InvalidConversionException($"Unsupported weight unit: {toUnit}");

        double kilograms = value * WeightFactors[fromUnit];

        return kilograms / WeightFactors[toUnit];
    }
}