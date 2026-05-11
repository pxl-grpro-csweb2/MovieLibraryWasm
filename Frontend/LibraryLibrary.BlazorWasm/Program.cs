using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MovieLibrary.BlazorWasm;

namespace MovieLibrary.BlazorWasm
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // OIDC authentication via Duende IdentityServer
            builder.Services.AddOidcAuthentication(options =>
            {
                options.ProviderOptions.Authority = "https://localhost:5001";
                options.ProviderOptions.ClientId = "movielibrary.blazor";
                options.ProviderOptions.ResponseType = "code";
                options.ProviderOptions.DefaultScopes.Add("movielibrary.read");
                options.ProviderOptions.DefaultScopes.Add("movielibrary.write");
                options.ProviderOptions.PostLogoutRedirectUri = "authentication/logout-callback";

                // Configure post-logout redirect
                options.ProviderOptions.PostLogoutRedirectUri = builder.HostEnvironment.BaseAddress + "authentication/logout-callback";
            });

            // Single HttpClient for all API calls (token is attached conditionally via TokenProvider)
            builder.Services.AddHttpClient("MovieLibrary.Api",
                client => client.BaseAddress = new Uri("https://localhost:5002/"));

            builder.Services.AddScoped<TokenProvider>();

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            await builder.Build().RunAsync();
        }
    }
}
