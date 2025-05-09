using MarketHome.Client;
using MarketHome.Client.Helper;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.NetworkInformation;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSessionStorageServices();

builder.Services.Configure<AppConfigWEB>(builder.Configuration.GetSection("AppConfigWEB"));

builder.Services.AddBlazorBootstrap();




builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<AppStateService>();


await builder.Build().RunAsync();
