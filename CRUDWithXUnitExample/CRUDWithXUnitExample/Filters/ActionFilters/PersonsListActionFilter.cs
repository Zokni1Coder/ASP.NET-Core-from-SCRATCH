using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDWithXUnitExample.Filters.ActionFilters
{
    public class PersonsListActionFilter : IActionFilter
    {
        //Példának kedvéért most csak egy egyszerű logolást végzünk, de itt lehetne bármilyen más logika is, például jogosultság ellenőrzés, adat előkészítés stb.
        private readonly ILogger<PersonsListActionFilter> _logger;

        public PersonsListActionFilter(ILogger<PersonsListActionFilter> logger)
        {
            this._logger = logger;
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Action metódus futása után végrehajtandó logika
            this._logger.LogInformation("PersonsListActionFilter: Action executed.");
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Action metódus futása előtt végrehajtandó logika
            this._logger.LogInformation("PersonsListActionFilter: Action executing.");
        }
    }
}
