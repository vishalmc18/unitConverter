using UnitConverter.Factory;
using UnitConverter.Models.Requests;
using UnitConverter.Models.Responses;
using UnitConverter.Services.Interfaces;

namespace UnitConverter.Services.Implementations;

public class ConversionService : IConversionService
{
    private readonly ConverterFactory _factory;
    private readonly ILogger<ConversionService> _logger;

    public ConversionService(
        ConverterFactory factory,
        ILogger<ConversionService> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public ConvertResponse Convert(ConvertRequest request)
    {
        _logger.LogInformation(
            "Converting {Value} {From} to {To}",
            request.Value,
            request.FromUnit,
            request.ToUnit);

        var converter = _factory.GetConverter(request.Category);

        var result = converter.Convert(
            request.FromUnit,
            request.ToUnit,
            request.Value);

        return new ConvertResponse
        {
            Category = request.Category,
            FromUnit = request.FromUnit,
            ToUnit = request.ToUnit,
            InputValue = request.Value,
            ConvertedValue = Math.Round(result, 4)
        };
    }
}