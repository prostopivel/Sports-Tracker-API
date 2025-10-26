using AutoMapper;
using FitnessTracker.Application.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;

namespace FitnessTracker.Application.Facades
{
    /// <summary>
    /// Facade service that orchestrates workout operations by coordinating multiple services.
    /// Provides a unified interface for complex workout workflows including file management and data processing.
    /// </summary>
    public class WorkoutsFacade
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IWorkoutService _workoutService;
        private readonly IAdvancedOperationsService _advancedOperationsService;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkoutsFacade"/> class.
        /// </summary>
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

        /// <summary>
        /// Retrieves a paginated and filtered list of workouts for a user with advanced query options.
        /// Applies filtering, sorting, and pagination before mapping results to DTOs.
        /// </summary>
        /// <returns>A collection of workout DTOs matching the specified criteria.</returns>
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

        /// <summary>
        /// Retrieves a specific workout for a user with access control and maps it to a DTO.
        /// </summary>
        /// <returns>The workout DTO if found and accessible.</returns>
        public async Task<GetWorkoutDto> GetForUserAsync(string workoutId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var result = await _workoutService.GetForUserAsync(workoutId, userId, cancellationToken);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        /// <summary>
        /// Creates a new workout for a user with progress photo management.
        /// Saves uploaded photos, creates workout entity, and returns the result as DTO.
        /// </summary>
        /// <returns>The created workout DTO with generated photo URLs.</returns>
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

        /// <summary>
        /// Updates an existing workout for a user.
        /// Maps the update DTO to entity and persists changes through the workout service.
        /// </summary>
        /// <returns>The updated workout DTO.</returns>
        public async Task<GetWorkoutDto> UpdateForUserAsync(UpdateWorkoutDto updateWorkoutDto,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var workout = _mapper.Map<Workout>(updateWorkoutDto);

            var result = await _workoutService.UpdateForUserAsync(workout, userId, cancellationToken);

            return _mapper.Map<GetWorkoutDto>(result);
        }

        /// <summary>
        /// Deletes a workout for a user and cleans up associated photo files.
        /// Retrieves the workout first to get photo URLs for cleanup, then deletes both data and files.
        /// </summary>
        public async Task DeleteForUserAsync(string workoutId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var workout = await _workoutService.GetForUserAsync(workoutId, userId, cancellationToken);

            _fileStorageService.DeleteWorkoutPhotos(userId, workout.ProgressPhotos);

            await _workoutService.DeleteForUserAsync(workoutId, userId, cancellationToken);
        }
    }
}