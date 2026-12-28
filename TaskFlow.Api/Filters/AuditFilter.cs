using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace TaskFlow.Api.Filters
{
    public class AuditFilter : IAsyncActionFilter
    {
        private readonly ILogger<AuditFilter> _logger;

        public AuditFilter(ILogger<AuditFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation(
                "User {UserId} executed {Action}",
                user,
                context.ActionDescriptor.DisplayName);

            await next();
        }
    }
}
