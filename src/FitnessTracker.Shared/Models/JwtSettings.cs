namespace FitnessTracker.Shared.Models
{
    /// <summary>
    /// Represents configuration settings for JWT (JSON Web Token) authentication.
    /// This class is typically bound to the <see cref="SECTION_NAME"/> section in app configuration files.
    /// </summary>
    public class JwtSettings
    {
        public const string SECTION_NAME = "JwtSettings";

        private const int DEFAULT_EXPIRE_MINUTES = 60;

        /// <summary>
        /// The secret key used for signing JWT tokens.
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// The issuer (who created and signed the token).
        /// </summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// The intended recipient of the token.
        /// </summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// The token expiration time in minutes.
        /// </summary>
        public int ExpireMinutes { get; set; } = DEFAULT_EXPIRE_MINUTES;
    }
}