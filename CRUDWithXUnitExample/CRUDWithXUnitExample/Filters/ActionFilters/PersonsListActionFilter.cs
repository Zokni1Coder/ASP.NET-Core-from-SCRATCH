using CRUDWithXUnitExample.Controllers;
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
            this._logger.LogInformation("{ActionFilter}: {Action} executed.", nameof(PersonsListActionFilter), nameof(OnActionExecuted));

            //Ezzel el tudjuk érni a Controllert, azaz a ViewData/ViwBag "tárolót" is.
            PersonsController personsController = (PersonsController)context.Controller;

            //A Context adatokat elmentjük egy key-value párba, hogy keresni tudjunk benne. 
            Dictionary<string, object?>? actionArguments = context.HttpContext.Items["Arguments"] as Dictionary<string, object?>;

            //Mivel az actionArguments lehet null, ezért null ellenőrzést végzünk, mielőtt hozzáférnénk a kulcsokhoz.
            if (actionArguments is not null)
            {
                if (actionArguments.ContainsKey("sortingOptions"))
                {
                    personsController.ViewBag.activeSorting = actionArguments["sortingOptions"]?.ToString();
                }
                if (actionArguments.ContainsKey("searchBy"))
                {
                    personsController.ViewBag.activeSearchKey = actionArguments["searchBy"]?.ToString();
                }
                if (actionArguments.ContainsKey("searchString"))
                {
                    personsController.ViewBag.activeSearchValue = actionArguments["searchString"]?.ToString();
                }
                if (actionArguments.ContainsKey("sortBy"))
                {
                    personsController.ViewBag.activeSortBy = actionArguments["sortBy"]?.ToString();
                }

                //Ha egyéb adatokat is szeretnénk átadni a View-nak, azt itt tehetjük meg. Például a táblázat oszlopainak neveit és a keresési opciókat.
                List<(string, string)> tableColumnHeaders = new List<(string, string)>() { (nameof(PersonResponse.PersonName), "Person Name"), (nameof(PersonResponse.Email), nameof(PersonResponse.Email)), (nameof(PersonResponse.DateOfBirth), "Date of Birth"), (nameof(PersonResponse.Age), nameof(PersonResponse.Age)), (nameof(PersonResponse.Gender), nameof(PersonResponse.Gender)), (nameof(PersonResponse.Country), nameof(PersonResponse.Country)), (nameof(PersonResponse.Address), nameof(PersonResponse.Address)), (nameof(PersonResponse.ReceiveNewsLetter), "Receive News Letter") };
                personsController.ViewBag.TableColumnHeaders = tableColumnHeaders;

                Dictionary<string, string> searchByOptions = new Dictionary<string, string>()
            {
                { nameof(PersonResponse.PersonName), "Person Name" },
                { nameof(PersonResponse.Email), "Email" },
                { nameof(PersonResponse.Address), "Address" },
                { nameof(PersonResponse.Country), "Country" },
                { nameof(PersonResponse.Gender), "Gender" }
            };
                personsController.ViewBag.searchByOptions = searchByOptions;
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Az ActionArguments-t elmentjük az HttpContext.Items-be, hogy később is elérhető legyen az OnActionExecuted-ben, mivel a két context nem ugyanaz.
            context.HttpContext.Items["Arguments"] = context.ActionArguments;

            // Action metódus futása előtt végrehajtandó logika
            this._logger.LogInformation("{ActionFilter}: {Action} executing.", nameof(PersonsListActionFilter), nameof(OnActionExecuting));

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
