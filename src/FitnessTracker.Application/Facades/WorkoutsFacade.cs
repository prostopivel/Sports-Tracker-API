using AutoMapper;
using FitnessTracker.Application.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;

namespace FitnessTracker.Application.Facades
{
    public class WorkoutsFacade
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IWorkoutService _workoutService;
        private readonly IMapper _mapper;

        public WorkoutsFacade(IFileStorageService fileStorageService,
            IWorkoutService workoutService,
            IMapper mapper)
        {
            _fileStorageService = fileStorageService;
            _workoutService = workoutService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetWorkoutDto>> GetUserWorkoutsAsync(string userId)
        {
            var result = await _workoutService.GetUserWorkoutsAsync(userId);

            return _mapper.Map<IEnumerable<GetWorkoutDto>>(result);
        }

        public async Task<GetWorkoutDto> GetForUserAsync(string workoutId, string userId)
        {
            var result = await _workoutService.GetForUserAsync(workoutId, userId);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        public async Task<GetWorkoutDto> AddForUserAsync(AddWorkoutDto addWorkoutDto, string userId)
        {
            var urls = await _fileStorageService.SaveWorkoutPhotosAsync(userId, addWorkoutDto.ProgressPhotos);

            var workout = _mapper.Map<Workout>(addWorkoutDto);
            workout.UserId = userId;
            workout.ProgressPhotos = [.. urls];
            workout.CreatedAt = DateTime.UtcNow;

            var result = await _workoutService.AddForUserAsync(workout, userId);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        public async Task<GetWorkoutDto> UpdateForUserAsync(UpdateWorkoutDto updateWorkoutDto, string userId)
        {
            var workout = _mapper.Map<Workout>(updateWorkoutDto);

            var result = await _workoutService.UpdateForUserAsync(workout, userId);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        public async Task DeleteForUserAsync(string workoutId, string userId)
        {
            var workout = await _workoutService.GetForUserAsync(workoutId, userId);

            _fileStorageService.DeleteWorkoutPhotos(workoutId, workout.ProgressPhotos);

            await _workoutService.DeleteForUserAsync(workoutId, userId);
        }
    }
}
