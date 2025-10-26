using FluentAssertions;
using System.Net;
using Xunit;

namespace FitnessTracker.IntegrationTests.Controllers
{
    public class MediaControllerTests : BaseIntegrationTest
    {
        public MediaControllerTests(IntegrationTestWebAppFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetPhoto_WithoutAuthentication_ReturnsUnauthorized()
        {
            // Arrange - no authentication

            // Act
            var response = await Client.GetAsync("/api/media/photos?photoUrl=test.jpg");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetPhoto_WithEmptyPhotoUrl_ReturnsNotFound()
        {
            // Arrange
            await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            // Act
            var response = await Client.GetAsync("/api/media/photos?photoUrl=hh");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetPhoto_WithoutPhotoUrl_ReturnsBadRequest()
        {
            // Arrange
            await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            // Act
            var response = await Client.GetAsync("/api/media/photos");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
