namespace FitnessTracker.API.DTOs
{
    public record ExerciseDto(
        string Name,
        List<SetDto> Sets);
}
