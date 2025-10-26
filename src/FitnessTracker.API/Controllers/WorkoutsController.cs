using FitnessTracker.API.DTOs.Workout;
using FitnessTracker.API.Extensions;
using FitnessTracker.Application.DTOs;
using FitnessTracker.Application.Facades;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutsController : BaseApiController
    {
        private readonly WorkoutsFacade _workoutsFacade;
        private readonly IValidator<AddWorkoutDto> _addWorkoutValidator;
        private readonly IValidator<UpdateWorkoutDto> _updateWorkoutValidator;

        public WorkoutsController(WorkoutsFacade workoutsFacade,
            IValidator<AddWorkoutDto> addWorkoutValidator,
            IValidator<UpdateWorkoutDto> updateWorkoutValidator)
        {
            _workoutsFacade = workoutsFacade;
            _addWorkoutValidator = addWorkoutValidator;
            _updateWorkoutValidator = updateWorkoutValidator;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<GetWorkoutDto>>> GetUserWorkouts(
            [FromQuery] AdvancedGetWorkoutDto? getWorkoutDto,
            CancellationToken cancellationToken = default)
        {
            var result = await _workoutsFacade.GetUserWorkoutsAsync(CurrentUserId,
                getWorkoutDto,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("{workoutId}")]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> GetWorkout([FromRoute] string workoutId,
            CancellationToken cancellationToken)
        {
            var result = await _workoutsFacade.GetForUserAsync(workoutId, CurrentUserId, cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> AddWorkout([FromForm] AddWorkoutFormRequest formRequest,
            CancellationToken cancellationToken)
        {
            var addWorkoutDto = formRequest.ConvertToAddWorkoutDto();

            await _addWorkoutValidator.ValidateRequestAsync(addWorkoutDto, cancellationToken);

            var result = await _workoutsFacade.AddForUserAsync(addWorkoutDto, CurrentUserId, cancellationToken);

            return Ok(result);
        }

        [HttpPut]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> UpdateWorkout([FromBody] UpdateWorkoutDto request,
            CancellationToken cancellationToken)
        {
            await _updateWorkoutValidator.ValidateRequestAsync(request, cancellationToken);

            var result = await _workoutsFacade.UpdateForUserAsync(request, CurrentUserId, cancellationToken);

            return Ok(result);
        }

        [HttpDelete("{workoutId}")]
        [Authorize]
        public async Task<IActionResult> DeleteWorkout([FromRoute] string workoutId,
            CancellationToken cancellationToken)
        {
            await _workoutsFacade.DeleteForUserAsync(workoutId, CurrentUserId, cancellationToken);

            return NoContent();
        }
    }
}