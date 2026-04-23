using HotelBooking.BlazorClient.Models;

namespace HotelBooking.BlazorClient.Services;

public interface IAuthService
{
    Task<AuthResponse> Register(RegisterModel registerModel);
    Task<AuthResponse> Login(LoginModel loginModel);
    Task Logout();
}