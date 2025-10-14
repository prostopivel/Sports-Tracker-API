using Microsoft.AspNetCore.Http;

namespace FitnessTracker.Shared.DTOs
{
    public record FileWithUrlDto(
        string Url,
        IFormFile File);
}
