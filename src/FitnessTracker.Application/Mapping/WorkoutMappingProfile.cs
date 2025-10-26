using AutoMapper;
using FitnessTracker.Application.DTOs;
using FitnessTracker.Core.Entities;

namespace FitnessTracker.Application.Mapping
{
    /// <summary>
    /// AutoMapper profile for workout-related entity and DTO mappings.
    /// Configures bidirectional mapping between <see cref="Workout"/> entities and their corresponding DTOs.
    /// </summary>
    public class WorkoutMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkoutMappingProfile"/> class.
        /// Configures all workout-related mappings including exercises and sets.
        /// </summary>
        public WorkoutMappingProfile()
        {
            // Workout -> GetWorkoutDto (Read operations)
            CreateMap<Workout, GetWorkoutDto>();

            // AddWorkoutDto -> Workout (Create operations)
            CreateMap<AddWorkoutDto, Workout>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UserId, opt => opt.Ignore());

            // UpdateWorkoutDto -> Workout (Update operations)
            CreateMap<UpdateWorkoutDto, Workout>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Exercise bidirectional mapping
            CreateMap<ExerciseDto, Exercise>();
            CreateMap<Exercise, ExerciseDto>();

            // Set bidirectional mapping
            CreateMap<SetDto, Set>();
            CreateMap<Set, SetDto>();
        }
    }
}