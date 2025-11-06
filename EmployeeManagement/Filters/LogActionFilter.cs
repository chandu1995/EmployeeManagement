using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeManagement.Filters
{
    public class LogActionFilter: ActionFilterAttribute
    {
        private readonly ILogger<LogActionFilter> _logger;
        public LogActionFilter(ILogger<LogActionFilter> logger)
        {
            _logger =
        logger;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation("Executing action: {Action}",
            context.ActionDescriptor.DisplayName);
            base.OnActionExecuting(context);
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation("Executed action: {Action}",
            context.ActionDescriptor.DisplayName);
            base.OnActionExecuted(context);
        }
    }
}
