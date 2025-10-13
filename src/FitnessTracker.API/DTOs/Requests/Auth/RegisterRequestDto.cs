namespace FitnessTracker.API.DTOs.Requests.Auth
{
    public record RegisterRequestDto(
        string Username,
        string Email,
        string Password);
}
