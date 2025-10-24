using AutoMapper;
using FitnessTracker.API.DTOs.Requests.Workout;
using FitnessTracker.API.DTOs.Responses.Workout;
using FitnessTracker.API.Extensions;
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
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;
        private readonly IValidator<AddWorkoutDto> _addWorkoutValidator;
        private readonly IValidator<UpdateWorkoutDto> _updateWorkoutValidator;

        public WorkoutsController(IWorkoutService workoutService,
            IFileStorageService fileStorageService,
            IMapper mapper,
            IValidator<AddWorkoutDto> addWorkoutValidator,
            IValidator<UpdateWorkoutDto> updateWorkoutValidator)
        {
            _workoutService = workoutService;
            _fileStorageService = fileStorageService;
            _mapper = mapper;
            _addWorkoutValidator = addWorkoutValidator;
            _updateWorkoutValidator = updateWorkoutValidator;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<GetWorkoutDto>>> GetUserWorkouts()
        {
            var result = await _workoutService.GetUserWorkoutsAsync(CurrentUserId);

            return Ok(_mapper.Map<IEnumerable<GetWorkoutDto>>(result));
        }

        [HttpGet("{workoutId}")]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> GetWorkout([FromRoute] string workoutId)
        {
            var result = await _workoutService.GetForUserAsync(workoutId, CurrentUserId);

            return Ok(_mapper.Map<GetWorkoutDto>(result));
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> AddWorkout([FromForm] AddWorkoutFormRequest formRequest)
        {
            var addWorkoutDto = formRequest.ConvertToAddWorkoutDto();

            var validationResult = await _addWorkoutValidator.ValidateAsync(addWorkoutDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    message = e.ErrorMessage
                });
                throw new Core.Exceptions.ValidationException("Validation failed", errors);
            }

            var urls = await _fileStorageService.SaveWorkoutPhotosAsync(CurrentUserId, addWorkoutDto.ProgressPhotos);

            var workout = _mapper.Map<Workout>(addWorkoutDto);
            workout.UserId = CurrentUserId;
            workout.ProgressPhotos = [.. urls];

            var result = await _workoutService.AddForUserAsync(workout, CurrentUserId);

            return Ok(_mapper.Map<GetWorkoutDto>(result));
        }

        [HttpPut]
        [Authorize]
        public async Task<ActionResult<GetWorkoutDto>> UpdateWorkout([FromBody] UpdateWorkoutDto request)
        {
            var validationResult = await _updateWorkoutValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    message = e.ErrorMessage
                });
                throw new Core.Exceptions.ValidationException("Validation failed", errors);
            }

            var workout = _mapper.Map<Workout>(request);

            var result = await _workoutService.UpdateForUserAsync(workout, CurrentUserId);

            return Ok(_mapper.Map<GetWorkoutDto>(result));
        }

        [HttpDelete("{workoutId}")]
        [Authorize]
        public async Task<IActionResult> DeleteWorkout([FromRoute] string workoutId)
        {
            var workout = await _workoutService.GetForUserAsync(workoutId, CurrentUserId);

            _fileStorageService.DeleteWorkoutPhotos(workoutId, workout.ProgressPhotos);

            await _workoutService.DeleteForUserAsync(workoutId, CurrentUserId);

            return NoContent();
        }
    }
}