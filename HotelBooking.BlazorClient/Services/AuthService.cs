using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Blazored.LocalStorage;
using HotelBooking.BlazorClient.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace HotelBooking.BlazorClient.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly ILocalStorageService _localStorage;

    public AuthService(HttpClient httpClient, AuthenticationStateProvider authenticationStateProvider, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _authenticationStateProvider = authenticationStateProvider;
        _localStorage = localStorage;
    }

    public async Task<AuthResponse> Register(RegisterModel registerModel)
    {
        var response = await _httpClient.PostAsJsonAsync("api/account/register", registerModel);
        if (!response.IsSuccessStatusCode)
            return new AuthResponse { IsSuccess = false, Error = "Помилка реєстрації" };

        return new AuthResponse { IsSuccess = true };
    }

    public async Task<AuthResponse> Login(LoginModel loginModel)
    {
        var response = await _httpClient.PostAsJsonAsync("api/account/login", loginModel);

        if (!response.IsSuccessStatusCode)
        {
            return new AuthResponse { IsSuccess = false, Error = "Невірний логін або пароль" };
        }

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AuthResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (result == null || string.IsNullOrEmpty(result.Token))
        {
            return new AuthResponse { IsSuccess = false, Error = "Токен не отримано від сервера" };
        }

        await _localStorage.SetItemAsync("authToken", result.Token);
        ((ApiAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(result.Token);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", result.Token);

        return new AuthResponse { IsSuccess = true };
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("authToken");
        ((ApiAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}