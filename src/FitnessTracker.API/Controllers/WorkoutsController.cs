using AutoMapper;
using FitnessTracker.API.DTOs.Requests.Workout;
using FitnessTracker.API.DTOs.Responses.Workout;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutsController : BaseApiController
    {
        private readonly IWorkoutService _workoutService;
        private readonly IMapper _mapper;
        private readonly IValidator<AddWorkoutDto> _addWorkoutValidator;
        private readonly IValidator<UpdateWorkoutDto> _updateWorkoutValidator;

        public WorkoutsController(IWorkoutService workoutService,
            IMapper mapper,
            IValidator<AddWorkoutDto> addWorkoutValidator,
            IValidator<UpdateWorkoutDto> updateWorkoutValidator)
        {
            _workoutService = workoutService;
            _mapper = mapper;
            _addWorkoutValidator = addWorkoutValidator;
            _updateWorkoutValidator = updateWorkoutValidator;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<GetWorkoutDto>>> GetUserWorkouts()
        {
            var result = await _workoutService.GetUserWorkoutsAsync(CurrentUserId);

            if (result == null)
            {
                return NotFound("Workout not found");
            }

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    error = result.Error
                });
            }

            return Ok(_mapper.Map<IEnumerable<GetWorkoutDto>>(result.Value));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> GetWorkout([FromRoute] string id)
        {
            var result = await _workoutService.GetForUserAsync(id, CurrentUserId);

            if (result == null)
            {
                return NotFound("Workout not found");
            }

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    error = result.Error
                });
            }

            return Ok(_mapper.Map<GetWorkoutDto>(result.Value));
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> AddWorkout([FromBody] AddWorkoutDto request)
        {
            var validationResult = await _addWorkoutValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(new
                {
                    errors = validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                });
            }

            var workout = _mapper.Map<Workout>(request);
            workout.UserId = CurrentUserId;

            var result = await _workoutService.AddForUserAsync(workout, CurrentUserId);

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    error = result.Error
                });
            }

            return Ok(_mapper.Map<GetWorkoutDto>(result.Value));
        }

        [HttpPut]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> UpdateWorkout([FromBody] UpdateWorkoutDto request)
        {
            var validationResult = await _updateWorkoutValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(new
                {
                    errors = validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                });
            }

            var workout = _mapper.Map<Workout>(request);
            var result = await _workoutService.UpdateForUserAsync(workout, CurrentUserId);

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    error = result.Error
                });
            }

            return Ok(_mapper.Map<GetWorkoutDto>(result.Value));
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteWorkout([FromRoute] string id)
        {
            var result = await _workoutService.DeleteForUserAsync(id, CurrentUserId);

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    error = result.Error
                });
            }

            return NoContent();
        }
    }
}