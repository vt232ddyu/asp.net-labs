using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using SurveyClient;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
builder.Services.AddScoped(sp => 
{
    var jsRuntime = sp.GetRequiredService<IJSRuntime>();
    var innerHandler = new HttpClientHandler();
    var httpClient = new HttpClient(new JwtAuthorizationMessageHandler(jsRuntime) { InnerHandler = innerHandler })
    {
        BaseAddress = new Uri("http://localhost:5138/")
    };
    return httpClient;
});

await builder.Build().RunAsync();
