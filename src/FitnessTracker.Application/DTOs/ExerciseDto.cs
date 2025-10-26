namespace FitnessTracker.Application.DTOs
{
    public record ExerciseDto(
        string Name,
        List<SetDto> Sets);
}
