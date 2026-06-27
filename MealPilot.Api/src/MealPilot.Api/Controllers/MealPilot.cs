using MealPilot.Api.DTOs;
using MealPilot.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Api.Controllers
{
    [ApiController]
    [Route("api/mealpilot")]
    public class MealPilotController : ControllerBase
    {
        private readonly IDifyService _difyService;

        public MealPilotController(IDifyService difyService)
        {
            _difyService = difyService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate(GenerateMealPlanRequestDto request)
        {
            var answer = await _difyService.GenerateMealPlanAsync(request);

            return Ok(new GenerateMealPlanResponseDto
            {
                Answer = answer
            });
        }
    }
}