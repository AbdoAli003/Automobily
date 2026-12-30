using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Automobily.Contracts.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace Automobily.WebApi.WasmClient.Services;

public class AutomobilyAuthenticationStateProvider : AuthenticationStateProvider
{
    private const string StorageKey = "automobily.tokens";

    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());
    private Task? _restoreTask;

    public AutomobilyAuthenticationStateProvider(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        // Restoration only occurs once, any synchronous restoration waits the same Task
        await (_restoreTask ??= RestoreAsync());
        return new AuthenticationState(_currentUser);
    }

    public async Task<bool> SignInAsync(IdentityTokenResponse tokens)
    {
        await ApplyTokensAsync(tokens);
        _restoreTask = Task.CompletedTask;

        var user = await LoadUserAsync();
        if (user is null)
        {
            await ClearAsync();
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
            return false;
        }

        _currentUser = user;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        return true;
    }

    public async Task SignOutAsync()
    {
        await ClearAsync();
        _restoreTask = Task.CompletedTask;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private async Task RestoreAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (string.IsNullOrWhiteSpace(json)) return;

            var tokens = JsonSerializer.Deserialize<IdentityTokenResponse>(json);
            if (tokens is null) { await ClearAsync(); return; }

            SetAuthorizationHeader(tokens);
            var user = await LoadUserAsync();

            if (user is null) // access token finished, try refresh token
            {
                var fresh = await RefreshAsync(tokens.RefreshToken);
                if (fresh is not null)
                {
                    await ApplyTokensAsync(fresh);
                    user = await LoadUserAsync();
                }
            }

            if (user is null) await ClearAsync();
            else _currentUser = user;
        }
        catch (HttpRequestException)
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<ClaimsPrincipal?> LoadUserAsync()
    {
        var response = await _http.GetAsync("customer/me");
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();

        var me = await response.Content.ReadFromJsonAsync<CustomerMeResponse>();
        if (me is null) return null;

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, me.CustomerId),
            new Claim(ClaimTypes.Name, me.CustomerName)
        }, authenticationType: "Bearer");

        return new ClaimsPrincipal(identity);
    }

    private async Task<IdentityTokenResponse?> RefreshAsync(string refreshToken)
    {
        _http.DefaultRequestHeaders.Authorization = null;
        var response = await _http.PostAsJsonAsync("refresh", new { refreshToken });
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<IdentityTokenResponse>()
            : null;
    }

    private async Task ApplyTokensAsync(IdentityTokenResponse tokens)
    {
        SetAuthorizationHeader(tokens);
        await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(tokens));
    }

    private void SetAuthorizationHeader(IdentityTokenResponse tokens) =>
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(tokens.TokenType, tokens.AccessToken);

    private async Task ClearAsync()
    {
        _http.DefaultRequestHeaders.Authorization = null;
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
        await _js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
    }
}