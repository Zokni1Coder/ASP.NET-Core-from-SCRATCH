using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using System.Diagnostics;

namespace CRUDWithXUnitExample.Filters.ActionFilters
{
    public class ResponseActionFilter : IActionFilter
    {
        private readonly ILogger<ResponseActionFilter> _logger;
        private readonly string key;
        private readonly string value;

        public ResponseActionFilter(ILogger<ResponseActionFilter> logger, string key, string value)
        {
            this._logger = logger;
            this.key = key;
            this.value = value;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            this._logger.LogInformation("{ActionFilter}: {Action} executed.", nameof(ResponseActionFilter), nameof(OnActionExecuted));

            //A Response objektumhoz hozzáadunk egy új header-t a megadott kulccsal és értékkel. A kulcs és az érték a konstruktorban lett megadva, így a filter használatakor testreszabható.
            context.HttpContext.Response.Headers[key] = value;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            this._logger.LogInformation("{ActionFilter}: {Action} executing.", nameof(ResponseActionFilter), nameof(OnActionExecuting));
        }
    }
}
