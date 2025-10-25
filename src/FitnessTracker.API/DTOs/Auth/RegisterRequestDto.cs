namespace FitnessTracker.API.DTOs.Auth
{
    public record RegisterRequestDto(
        string Username,
        string Email,
        string Password);
}
