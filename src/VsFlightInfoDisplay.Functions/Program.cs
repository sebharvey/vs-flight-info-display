using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VsFlightInfoDisplay.Functions.Configuration;
using VsFlightInfoDisplay.Functions.Repository;
using VsFlightInfoDisplay.Functions.Service;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services
            .AddOptions<DataSourceConfiguration>()
            .Bind(context.Configuration.GetSection("BackendTest:DataSource"))
            .ValidateDataAnnotations();

        services.AddSingleton<IFlightInfoRepository, FlightInfoRepository>();
        services.AddSingleton<IFlightInfoService, FlightInfoService>();

        // Serialise DayOfWeek values as their names (e.g. "Monday") rather than integers.
        services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
    })
    .Build();

host.Run();
