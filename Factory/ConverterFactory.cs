using UnitConverter.Exceptions;
using UnitConverter.Strategies.Interfaces;

namespace UnitConverter.Factory;

public class ConverterFactory
{
    private readonly IEnumerable<IUnitConverter> _converters;

    public ConverterFactory(IEnumerable<IUnitConverter> converters)
    {
        _converters = converters;
    }

    public IUnitConverter GetConverter(string category)
    {
        var converter = _converters.FirstOrDefault(x =>
            x.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (converter == null)
            throw new InvalidConversionException($"Unsupported category: {category}");

        return converter;
    }
}