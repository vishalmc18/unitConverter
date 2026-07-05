using UnitConverter.Models.Requests;
using UnitConverter.Models.Responses;

namespace UnitConverter.Services.Interfaces
{
    public interface IConversionService
    {
        ConvertResponse Convert(ConvertRequest request);
    }
}