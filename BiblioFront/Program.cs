using BiblioFront;
using BiblioFront.Servicios;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var urlLocal = "https://biblioback20260603211921-gnbubzh5fkhshff6.canadacentral-01.azurewebsites.net";

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(urlLocal) });
builder.Services.AddScoped<IRepositorio, Repositorio>();

await builder.Build().RunAsync();