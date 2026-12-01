using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using RepositoryContracts;
using Rotativa.AspNetCore;
using ServiceContract;
using Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//Hozzáadjuk a builderhez a Serilog-ot, hogy a Serilog-ot használjuk a logoláshoz.
builder.Host.UseSerilog((HostBuilderContext context, IServiceProvider services, LoggerConfiguration loggerconfiguration) =>
{
    loggerconfiguration.ReadFrom.Configuration(context.Configuration) //A Serilog konfigurációját a appsettings.json-ból olvassa be.
    .ReadFrom.Services(services);//A Serilog konfigurációját a DI konténerből is olvassa be, így a Serilog képes lesz logolni a DI konténerben lévő szolgáltatásokat is.
});

/*Ha nem szeretnénk az összes Logging Providert
  használni, akkor eképpen tudjuk kikapcsolni
  őket.   
*/
//Először kitöröljük mindet
//builder.Host.ConfigureLogging(logging => {
//    logging.ClearProviders();
//});
//Majd hozzáadjuk az általunk választottat.
//builder.Logging.AddConsole();
//builder.Logging.AddDebug();
//builder.Logging.AddEventLog();

//Hozzá kell adni a logging service-t.
//builder.Services.AddHttpLogging(option =>
//{
//    //itt állítod be hogy milyen adatokat logoljon. Body sehol nem ajánlott. 
//    option.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestPropertiesAndHeaders | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponsePropertiesAndHeaders;
//});

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
builder.Services.AddScoped<IPersonsRepository, PersonRepository>();

builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IPersonService, PersonService>();
//Megadjuk a IoC Poolba a db kapcsolatot.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    //Mivel a DbContext univerzális, ezért megadjuk hogy SqlServer-rel fog együtt dolgozni.
    //Itt adjuk meg a Connection stringet is.
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnecion"));
});
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();



//Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PersonsDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False
var app = builder.Build();

app.Logger.LogDebug("LogDebug");
app.Logger.LogInformation("LogInformation");
app.Logger.LogWarning("LogWarning");
app.Logger.LogError("LogError");
app.Logger.LogCritical("LogCritical");

//Ha a Use.Rotativa()-t használom valamiért néha rövid időn belül leállítja a programot miután megkaptam új tabban a pdf fájlt. Hogy ezt elkerüld, használd a felette lévő kikommentelt részt.

//Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");
app.UseRotativa();
app.UseStaticFiles();
app.MapControllers();

app.UseSerilogRequestLogging();

//Be kell tenni a hívási láncba (pipelineba) és ezzel fogjuk aktiválni
//a service funkcióját.
//app.UseHttpLogging();

app.Run();
