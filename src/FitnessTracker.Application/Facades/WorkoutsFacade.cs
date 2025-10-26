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
        private readonly IAdvancedOperationsService _advancedOperationsService;
        private readonly IMapper _mapper;

        public WorkoutsFacade(IFileStorageService fileStorageService,
            IWorkoutService workoutService,
            IAdvancedOperationsService advancedOperationsService,
            IMapper mapper)
        {
            _fileStorageService = fileStorageService;
            _workoutService = workoutService;
            _advancedOperationsService = advancedOperationsService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetWorkoutDto>> GetUserWorkoutsAsync(string userId,
            AdvancedGetWorkoutDto? getWorkoutDto,
            CancellationToken cancellationToken = default)
        {
            var filtration = _advancedOperationsService.GetFiltersExpression(getWorkoutDto?.Filters);
            var sortingBy = _advancedOperationsService.GetSortingExpression(getWorkoutDto?.SortingType);

            var result = await _workoutService.GetUserWorkoutsAsync(userId,
                getWorkoutDto?.PageNumber ?? 1,
                getWorkoutDto?.PageSize ?? int.MaxValue,
                filtration,
                sortingBy,
                cancellationToken);

            return _mapper.Map<IEnumerable<GetWorkoutDto>>(result);
        }

        public async Task<GetWorkoutDto> GetForUserAsync(string workoutId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var result = await _workoutService.GetForUserAsync(workoutId, userId, cancellationToken);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        public async Task<GetWorkoutDto> AddForUserAsync(AddWorkoutDto addWorkoutDto,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var urls = await _fileStorageService.SaveWorkoutPhotosAsync(userId, addWorkoutDto.ProgressPhotos, cancellationToken);

            var workout = _mapper.Map<Workout>(addWorkoutDto);
            workout.UserId = userId;
            workout.ProgressPhotos = [.. urls];
            workout.CreatedAt = DateTime.UtcNow;

            var result = await _workoutService.AddForUserAsync(workout, userId, cancellationToken);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        public async Task<GetWorkoutDto> UpdateForUserAsync(UpdateWorkoutDto updateWorkoutDto,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var workout = _mapper.Map<Workout>(updateWorkoutDto);

            var result = await _workoutService.UpdateForUserAsync(workout, userId, cancellationToken);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        public async Task DeleteForUserAsync(string workoutId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var workout = await _workoutService.GetForUserAsync(workoutId, userId, cancellationToken);

            _fileStorageService.DeleteWorkoutPhotos(workoutId, workout.ProgressPhotos);

            await _workoutService.DeleteForUserAsync(workoutId, userId, cancellationToken);
        }
    }
}
