using Microsoft.AspNetCore.Mvc.Filters;

namespace E_CommerceApi.Filters
{
    public class LogActivityFilter : IActionFilter
    {
        private readonly ILogger<LogActivityFilter> _logger;
        public LogActivityFilter(ILogger<LogActivityFilter> logger)
        {
            _logger = logger;
        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation($"Before {context.ActionDescriptor.DisplayName} Execute");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation($"After {context.ActionDescriptor.DisplayName} Execute");
        }
    }
}
