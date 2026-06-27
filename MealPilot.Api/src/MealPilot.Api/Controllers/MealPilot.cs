using MealPilot.Api.Common;
using MealPilot.Api.DTOs;
using MealPilot.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Api.Controllers
{
    [ApiController]
    public class MealPilotController : ControllerBase
    {
        private readonly IDifyService _difyService;
        private readonly ILogger<MealPilotController> _logger;

        public MealPilotController(
            IDifyService difyService,
            ILogger<MealPilotController> logger)
        {
            _difyService = difyService;
            _logger = logger;
        }

        [HttpPost("api/v1/mealpilot/generate")]
        public async Task<IActionResult> Generate(
            GenerateMealPlanRequestDto request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Executing meal plan generation request.");

            var response = await GenerateMealPlanResponseAsync(
                request,
                cancellationToken);

            return Ok(ApiResponse<GenerateMealPlanResponseDto>.Ok(
                response,
                "Meal plan generated successfully."));
        }

        [HttpPost("api/mealpilot/generate")]
        public async Task<IActionResult> GenerateLegacy(
            GenerateMealPlanRequestDto request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Executing legacy meal plan generation request.");

            var response = await GenerateMealPlanResponseAsync(
                request,
                cancellationToken);

            return Ok(response);
        }

        private async Task<GenerateMealPlanResponseDto> GenerateMealPlanResponseAsync(
            GenerateMealPlanRequestDto request,
            CancellationToken cancellationToken)
        {
            var answer = await _difyService.GenerateMealPlanAsync(
                request,
                cancellationToken);

            return new GenerateMealPlanResponseDto
            {
                Answer = answer
            };
        }
    }
}
