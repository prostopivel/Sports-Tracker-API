using AutoMapper;
using FitnessTracker.API.DTOs;
using FitnessTracker.API.DTOs.Requests.Workout;
using FitnessTracker.API.DTOs.Responses.Workout;
using FitnessTracker.Core.Entities;

namespace FitnessTracker.API.Mapping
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
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore());

            CreateMap<ExerciseDto, Exercise>();
            CreateMap<Exercise, ExerciseDto>();

            CreateMap<SetDto, Set>();
            CreateMap<Set, SetDto>();
        }
    }
}
