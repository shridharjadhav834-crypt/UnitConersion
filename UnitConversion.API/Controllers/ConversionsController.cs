using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Application.Features.Conversions.Dtos;
using UnitConversion.Application.Features.Conversions.Interfaces;

namespace UnitConversion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversionsController : ControllerBase
    {
        private readonly IConversionService _service;

        public ConversionsController(
            IConversionService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Convert(
            [FromBody] ConvertRequest request)
        {
            var result =
                _service.Convert(request);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
