using Blazor.Clean;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazor.Clean.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<ServicioAlumnos>();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5207") });


await builder.Build().RunAsync();
