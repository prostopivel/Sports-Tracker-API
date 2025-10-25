using FitnessTracker.Application.DTOs;

namespace FitnessTracker.API.DTOs
{
    public record ExercisesContainer(
        List<ExerciseDto> Items);
}
