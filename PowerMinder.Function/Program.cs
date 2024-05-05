using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PowerMinder.Core;
using PowerMinder.Core.Entity;
using PowerMinder.Engine.Helpers;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        IConfigurationRoot configurationRoot = new ConfigurationBuilder().AddJsonFile($"appsettings.json").Build();
        services.Configure<PowerMinderSettings>(configurationRoot.GetSection("AppSettings"));

        var serviceProvider = services.BuildServiceProvider();
        var powerMinderSettings = serviceProvider.GetRequiredService<IOptions<PowerMinderSettings>>().Value;

        var connectionStrings = powerMinderSettings.connectionStrings;

        services.AddDbContext<EntityContext>(options => options.UseSqlServer(connectionStrings.PowerMinder_ConnectionString), ServiceLifetime.Singleton);
        services.AddDbContext<AccountContext>(options => options.UseSqlServer(connectionStrings.Account_ConnectionString), ServiceLifetime.Singleton);

        services.AddScoped<IUtility, Utility>();

        services.AddScoped<ReminderCore, ReminderCore>();


    })
    .Build();

host.Run();
