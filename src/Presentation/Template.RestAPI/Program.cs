using Scalar.AspNetCore;
using Template.RestAPI.Configurations.ConfigurationRoot;
using Template.RestAPI.Configurations.Services;

var config = ConfigurationRootKit
    .GetConfiguration("appsettings.json");

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = config.GetValue(
        "environment", defaultValue: "Development"),
});

#region Kestrel

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000);
    options.ListenLocalhost(5001, listen =>
    {
        listen.UseHttps();
    });
});

#endregion

var services = builder.Services;

services
    .AddRouting()
    .AddHttpContextAccessor()
    .AddControllers();

services.AddOpenApi();

builder.Host.SetupAutofac(config);

var app = builder.Build();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapOpenApi();

app.MapScalarApiReference("/docs");

app.Run();