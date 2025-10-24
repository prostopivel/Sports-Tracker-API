using Microsoft.IdentityModel.Tokens;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface ISigningCredentialsProvider
    {
        SigningCredentials GetSigningCredentials();
    }
}
