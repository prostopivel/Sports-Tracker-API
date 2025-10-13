namespace FitnessTracker.API.DTOs.Requests.Auth
{
    public record LoginRequestDto(
        string Email,
        string Password);
}
