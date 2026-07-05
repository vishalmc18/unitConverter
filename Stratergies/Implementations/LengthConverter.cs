using UnitConverter.Constants;
using UnitConverter.Exceptions;
using UnitConverter.Strategies.Interfaces;

namespace UnitConverter.Strategies.Implementations;

public class LengthConverter : IUnitConverter
{
    public string Category => ConversionCategories.Length;

    private static readonly Dictionary<string, double> LengthFactors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { LengthUnits.Meter, 1 },
            { LengthUnits.Kilometer, 1000 },
            { LengthUnits.Centimeter, 0.01 },
            { LengthUnits.Foot, 0.3048 },
            { LengthUnits.Inch, 0.0254 }
        };

    public double Convert(string fromUnit, string toUnit, double value)
    {
        if (!LengthFactors.ContainsKey(fromUnit))
            throw new InvalidConversionException($"Unsupported length unit: {fromUnit}");

        if (!LengthFactors.ContainsKey(toUnit))
            throw new InvalidConversionException($"Unsupported length unit: {toUnit}");

        double meters = value * LengthFactors[fromUnit];

        return meters / LengthFactors[toUnit];
    }
}