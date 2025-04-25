using MarketHome.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
//var settings = new ClientAppSettings();
//builder.Configuration.Bind(settings);
//builder.Services.AddSingleton(settings);

//builder.Services.Configure<ClientAppSettings>(
//    builder.Configuration.GetSection("ClientAppSettings"));

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
