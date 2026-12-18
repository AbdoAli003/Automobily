using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;


namespace Automobily.WebApi.WasmClient.Services;

public class AutomobilyAuthenticationStateProvider : AuthenticationStateProvider
{

    private ClaimsPrincipal currentUser = new ClaimsPrincipal(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(currentUser));
    }

    public void MarkUserAsAuthenticated(string identifier)
    {
        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.Name, identifier)
            }, authenticationType: "Bearer");

        currentUser = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void MarkUserAsLoggedOut()
    {
        currentUser = new ClaimsPrincipal(new ClaimsIdentity());
    }
}
