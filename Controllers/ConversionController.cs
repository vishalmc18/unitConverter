using Microsoft.AspNetCore.Mvc;
using UnitConverter.Models.Requests;
using UnitConverter.Services.Interfaces;

namespace UnitConverter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _service;

    public ConversionController(IConversionService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Convert(ConvertRequest request)
    {
        var response = _service.Convert(request);

        return Ok(response);
    }
}