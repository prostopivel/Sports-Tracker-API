using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.API.Controllers
{
    public class BaseApiController : ControllerBase
    {
        protected string CurrentUserId
        {
            get
            {
                var userId = HttpContext.Items["UserId"]?.ToString();

                if (string.IsNullOrEmpty(userId))
                {
                    throw new InvalidOperationException("UserId is not available. UserIdMiddleware is required.");
                }

                return userId;
            }
        }
    }
}
