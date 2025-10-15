using FitnessTracker.IntegrationTests.Utilities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Xunit;

namespace FitnessTracker.IntegrationTests.Controllers
{
    public class AuthControllerTests : BaseIntegrationTest
    {
        public AuthControllerTests(IntegrationTestWebAppFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task Register_WithValidData_ReturnsOkWithToken()
        {
            // Arrange
            var registerRequest = new
            {
                Username = TestConstants.Users.TestUsername,
                Email = TestConstants.Users.TestEmail,
                Password = TestConstants.Users.TestPassword
            };

            // Act
            var response = await Client.PostAsync("/api/auth/register", CreateJsonContent(registerRequest));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var token = await response.Content.ReadAsStringAsync();
            token = token.Trim('"');

            token.Should().NotBeNullOrEmpty();

            var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == registerRequest.Email);
            user.Should().NotBeNull();
            user.Username.Should().Be(registerRequest.Username);
        }

        [Fact]
        public async Task Register_WithInvalidEmail_ReturnsBadRequest()
        {
            // Arrange
            var registerRequest = new
            {
                Username = TestConstants.Users.TestUsername,
                Email = "invalid-email",
                Password = TestConstants.Users.TestPassword
            };

            // Act
            var response = await Client.PostAsync("/api/auth/register", CreateJsonContent(registerRequest));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Register_WithWeakPassword_ReturnsBadRequest()
        {
            // Arrange
            var registerRequest = new
            {
                Username = TestConstants.Users.TestUsername,
                Email = TestConstants.Users.TestEmail,
                Password = "invalid-possword"
            };

            // Act
            var response = await Client.PostAsync("/api/auth/register", CreateJsonContent(registerRequest));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsOkWithToken()
        {
            // Arrange
            var registerRequest = new
            {
                Username = TestConstants.Users.TestUsername,
                Email = TestConstants.Users.TestEmail,
                Password = TestConstants.Users.TestPassword
            };

            await Client.PostAsync("/api/auth/register", CreateJsonContent(registerRequest));

            var loginRequest = new
            {
                Email = TestConstants.Users.TestEmail,
                Password = TestConstants.Users.TestPassword
            };

            // Act
            var response = await Client.PostAsync("/api/auth/login", CreateJsonContent(loginRequest));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var token = await response.Content.ReadAsStringAsync();
            token = token.Trim('"');

            token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginRequest = new
            {
                Email = TestConstants.Users.TestEmail,
                Password = TestConstants.Users.TestPassword
            };

            // Act
            var response = await Client.PostAsync("/api/auth/login", CreateJsonContent(loginRequest));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
