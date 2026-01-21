global using MudBlazor;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using SensorManager.Interface;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var sensorManagerApiAddress = builder.Configuration["SensorManagerApiAddress"]
    ?? throw new InvalidOperationException("SensorManagerApiAddress is not configured in appsettings.json");

builder.Services.AddHttpClient("SensorManagerApi", client =>
{
    client.BaseAddress = new Uri(sensorManagerApiAddress);
});

builder.Services.AddMudServices();

await builder.Build().RunAsync();
