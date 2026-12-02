using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using ServiceContract.DTOs;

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

            // Ellenőrizzük, hogy a searchBy paraméter létezik-e az ActionArguments-ben. Ha nem létezik, akkor alapértelmezett értéket adunk neki.
            if (context.ActionArguments.ContainsKey("searchBy"))
            {
                string? searchBy = Convert.ToString(context.ActionArguments["searchBy"]);

                this._logger.LogInformation("PersonsListActionFilter: searchBy parameter is {searchBy}.", searchBy);

                var propertyList = new List<string>()
                    {
                       nameof(PersonResponse.PersonName),
                         nameof(PersonResponse.Email),
                         nameof(PersonResponse.Address),
                         nameof(PersonResponse.Country),
                         nameof(PersonResponse.DateOfBirth),
                         nameof(PersonResponse.Gender)
                    };
                if (!propertyList.Any(prop => prop == searchBy))
                {
                    searchBy = nameof(PersonResponse.PersonName);
                    this._logger.LogWarning("PersonsListActionFilter: Invalid searchBy parameter. Defaulting to {searchBy}.", searchBy);
                    context.ActionArguments["searchBy"] = searchBy; 
                }
            }
        }
    }
}
