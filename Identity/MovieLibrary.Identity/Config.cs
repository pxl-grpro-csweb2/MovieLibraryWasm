using Duende.IdentityServer.Models;

namespace MovieLibrary.Identity;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResource("roles", ["role"])
    ];

    //TODO: Add Scopes, Clients...
    public static IEnumerable<ApiScope> ApiScopes =>
    new ApiScope[]
    {
        new ApiScope("movielibrary.read", "Read access to movie library"),
        new ApiScope("movielibrary.write", "Write access to movie library")
    };

    public static IEnumerable<ApiResource> ApiResources =>
    [
        new ApiResource("movielibrary.api", "Movie Library API")
        {
            UserClaims = { "role" },
            Scopes = { "movielibrary.read", "movielibrary.write" }
        }
    ];

    public static IEnumerable<Client> Clients =>
    [
        // Machine-to-machine client using client credentials
        new Client
        {
            ClientId = "movielibrary.api",
            ClientName = "Movie Library API Client (M2M)",
            AllowedGrantTypes = GrantTypes.ClientCredentials,
            ClientSecrets = { new Secret("api-client-secret".Sha256()) },
            AllowedScopes = { "movielibrary.read", "movielibrary.write", "roles" }
        },

        // MVC web app using authorization code flow + PKCE
        new Client
        {
            ClientId = "movielibrary.ui",
            ClientName = "Movie Library MVC UI",
            AllowedGrantTypes = GrantTypes.Code,
            RequirePkce = true,
            ClientSecrets = { new Secret("ui-client-secret".Sha256()) },

            RedirectUris = { "https://localhost:5003/signin-oidc" },
            PostLogoutRedirectUris = { "https://localhost:5003/signout-callback-oidc" },
            FrontChannelLogoutUri = "https://localhost:5003/signout-oidc",

            AllowedScopes = { "openid", "profile", "roles", "movielibrary.read", "movielibrary.write" },

            // Return access token alongside identity token so the UI can call the API
            AllowOfflineAccess = true,
            AlwaysIncludeUserClaimsInIdToken = true
        },

        new Client
{
    ClientId = "movielibrary.blazor",
    ClientName = "Movie Library Blazor WebAssembly",
    AllowedGrantTypes = GrantTypes.Code,
    RequirePkce = true,
    RequireClientSecret = false,  // Public client: SPA cannot safely store a secret

    AllowedCorsOrigins = { "https://localhost:5004" },

    RedirectUris =
    {
        "https://localhost:5004/authentication/login-callback"
    },
    PostLogoutRedirectUris =
    {
        "https://localhost:5004/authentication/logout-callback"
    },

    AllowedScopes =
    {
        "openid",
        "profile",
        "movielibrary.read",
        "movielibrary.write"
    },

    AlwaysIncludeUserClaimsInIdToken = true
}
    ];



}
