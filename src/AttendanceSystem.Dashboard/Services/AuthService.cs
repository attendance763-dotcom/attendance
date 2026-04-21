using AttendanceSystem.Dashboard.Models;
using System.Net.Http.Json;

namespace AttendanceSystem.Dashboard.Services;

public class AuthService
{
    private readonly HttpClient _http;

    public AuthService(HttpClient http)
    {
        _http = http;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest req, AuthState authState)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("api/users/register", req);
            if (!resp.IsSuccessStatusCode) return null;

            var authResponse = await resp.Content.ReadFromJsonAsync<AuthResponse>();
            if (authResponse != null)
            {
                authState.IsAuthenticated = true;
                authState.Role = authResponse.Role;
                authState.Token = authResponse.Token;
            }
            return authResponse;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Register Exception: {ex.Message}");
            return null;
        }
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest req, AuthState authState)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("api/users/login", req);
            if (!resp.IsSuccessStatusCode)
            {
                var errorContent = await resp.Content.ReadAsStringAsync();
                Console.WriteLine($"Login API Error: {resp.StatusCode} - {errorContent}");
                return null;
            }

            var authResponse = await resp.Content.ReadFromJsonAsync<AuthResponse>();
            Console.WriteLine($"Login Response - Username: {authResponse?.Username}, Role: {authResponse?.Role}, Token: {(authResponse?.Token?.Length > 0 ? "Present" : "Missing")}");
            
            if (authResponse != null)
            {
                authState.IsAuthenticated = true;
                authState.Role = authResponse.Role;
                authState.Token = authResponse.Token;
            }
            
            return authResponse;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Login Exception: {ex.Message}");
            return null;
        }
    }

    public void Logout(AuthState authState)
    {
        authState.IsAuthenticated = false;
        authState.Role = null;
        authState.Token = null;
    }
}
