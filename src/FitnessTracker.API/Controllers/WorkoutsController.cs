using AutoMapper;
using FitnessTracker.API.DTOs;
using FitnessTracker.API.DTOs.Requests;
using FitnessTracker.API.DTOs.Requests.Workout;
using FitnessTracker.API.DTOs.Responses.Workout;
using FitnessTracker.API.Mapping;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text.Json;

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
        private readonly JsonSerializerOptions _jsonOptions;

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

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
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
        public async Task<ActionResult<GetWorkoutDto>> GetWorkout([FromRoute] string userId)
        {
            var result = await _workoutService.GetForUserAsync(userId, CurrentUserId);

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
        public async Task<ActionResult<GetWorkoutDto>> AddWorkout([FromForm] AddWorkoutFormRequest formRequest)
        {
            if (formRequest == null)
            {
                return BadRequest("Request cannot be empty");
            }

            List<ExerciseDto> exercises;

            try
            {
                exercises = JsonSerializer.Deserialize<List<ExerciseDto>>(
                    formRequest.ExercisesJson, _jsonOptions) ?? [];
            }
            catch (JsonException ex)
            {
                return BadRequest($"Invalid ExercisesJson format: {ex.Message}");
            }

            if (exercises.Count == 0)
            {
                return BadRequest("Exercises cannot be empty");
            }

            var addWorkoutDto = new AddWorkoutDto(
                formRequest.Title,
                formRequest.Type,
                exercises,
                TimeSpan.Parse(formRequest.Duration),
                formRequest.CaloriesBurned,
                formRequest.ProgressPhotos,
                formRequest.WorkoutDate
            );


            var validationResult = await _addWorkoutValidator.ValidateAsync(addWorkoutDto);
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

            var urlsResult = await _fileStorageService.SaveWorkoutPhotosAsync(CurrentUserId, addWorkoutDto.ProgressPhotos);

            if (!urlsResult.IsSuccess || urlsResult.Value == null)
            {
                return BadRequest(urlsResult.Error);
            }

            var workout = _mapper.Map<Workout>(addWorkoutDto);
            workout.UserId = CurrentUserId;
            workout.ProgressPhotos = [.. urlsResult.Value];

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
        public async Task<IActionResult> DeleteWorkout([FromRoute] string userId)
        {
            var workoutResult = await _workoutService.GetForUserAsync(userId, CurrentUserId);

            if (workoutResult == null)
            {
                return NotFound("Workout not found");
            }

            if (!workoutResult.IsSuccess || workoutResult.Value == null)
            {
                return BadRequest(new
                {
                    error = workoutResult.Error
                });
            }

            var photoResult = _fileStorageService.DeleteWorkoutDirectory(userId, workoutResult.Value.ProgressPhotos);

            if (!photoResult.IsSuccess)
            {
                return BadRequest(new
                {
                    error = photoResult.Error
                });
            }

            var result = await _workoutService.DeleteForUserAsync(userId, CurrentUserId);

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