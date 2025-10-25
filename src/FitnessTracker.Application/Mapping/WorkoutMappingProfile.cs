using AutoMapper;
using FitnessTracker.Application.DTOs;
using FitnessTracker.Core.Entities;

namespace FitnessTracker.Application.Mapping
{
    public class WorkoutMappingProfile : Profile
    {
        public WorkoutMappingProfile()
        {
            CreateMap<Workout, GetWorkoutDto>();

            CreateMap<AddWorkoutDto, Workout>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UserId, opt => opt.Ignore());

            CreateMap<UpdateWorkoutDto, Workout>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<ExerciseDto, Exercise>();
            CreateMap<Exercise, ExerciseDto>();

            CreateMap<SetDto, Set>();
            CreateMap<Set, SetDto>();
        }
    }
}
