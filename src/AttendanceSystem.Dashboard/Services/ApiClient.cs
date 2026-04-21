using System.Net.Http.Json;
using AttendanceSystem.Shared.DTOs;
using AttendanceSystem.Shared.Models;

namespace AttendanceSystem.Dashboard.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    // Users
    public Task<List<User>?> GetUsersAsync()
        => _http.GetFromJsonAsync<List<User>>("api/users");

    public Task<User?> GetUserAsync(string id)
        => _http.GetFromJsonAsync<User>($"api/users/{id}");

    public async Task<User?> CreateUserAsync(User user)
    {
        var response = await _http.PostAsJsonAsync("api/users", user);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<User>();
    }

    public async Task UpdateUserAsync(string id, User user)
    {
        var response = await _http.PutAsJsonAsync($"api/users/{id}", user);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteUserAsync(string id)
    {
        var response = await _http.DeleteAsync($"api/users/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Students
    public Task<List<Student>?> GetStudentsAsync()
        => _http.GetFromJsonAsync<List<Student>>("api/students");

    public Task<Student?> GetStudentAsync(string id)
        => _http.GetFromJsonAsync<Student>($"api/students/{id}");

    public async Task<Student?> CreateStudentAsync(Student student)
    {
        var response = await _http.PostAsJsonAsync("api/students", student);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Student>();
    }

    public async Task UpdateStudentAsync(string id, Student student)
    {
        var response = await _http.PutAsJsonAsync($"api/students/{id}", student);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteStudentAsync(string id)
    {
        var response = await _http.DeleteAsync($"api/students/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Units
    public Task<List<Unit>?> GetUnitsAsync()
        => _http.GetFromJsonAsync<List<Unit>>("api/units");

    public Task<Unit?> GetUnitAsync(string id)
        => _http.GetFromJsonAsync<Unit>($"api/units/{id}");

    public async Task<Unit?> CreateUnitAsync(Unit unit)
    {
        var response = await _http.PostAsJsonAsync("api/units", unit);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Unit>();
    }

    public async Task UpdateUnitAsync(string id, Unit unit)
    {
        var response = await _http.PutAsJsonAsync($"api/units/{id}", unit);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteUnitAsync(string id)
    {
        var response = await _http.DeleteAsync($"api/units/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Rooms
    public Task<List<Room>?> GetRoomsAsync()
        => _http.GetFromJsonAsync<List<Room>>("api/rooms");

    public Task<Room?> GetRoomAsync(string id)
        => _http.GetFromJsonAsync<Room>($"api/rooms/{id}");

    public async Task<Room?> CreateRoomAsync(Room room)
    {
        var response = await _http.PostAsJsonAsync("api/rooms", room);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Room>();
    }

    public async Task UpdateRoomAsync(string id, Room room)
    {
        var response = await _http.PutAsJsonAsync($"api/rooms/{id}", room);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteRoomAsync(string id)
    {
        var response = await _http.DeleteAsync($"api/rooms/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Sessions
    public Task<List<Session>?> GetSessionsAsync()
        => _http.GetFromJsonAsync<List<Session>>("api/sessions");

    public Task<Session?> GetSessionAsync(string id)
        => _http.GetFromJsonAsync<Session>($"api/sessions/{id}");

    public Task<List<Session>?> GetSessionsByUnitAsync(string unitId)
        => _http.GetFromJsonAsync<List<Session>>($"api/sessions/by-unit/{unitId}");

    public async Task<Session?> CreateSessionAsync(Session session)
    {
        var response = await _http.PostAsJsonAsync("api/sessions", session);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Session>();
    }

    public async Task UpdateSessionAsync(string id, Session session)
    {
        var response = await _http.PutAsJsonAsync($"api/sessions/{id}", session);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteSessionAsync(string id)
    {
        var response = await _http.DeleteAsync($"api/sessions/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Attendance
    public Task<List<AttendanceLog>?> GetAttendanceBySessionAsync(string sessionId)
        => _http.GetFromJsonAsync<List<AttendanceLog>>($"api/attendance/by-session/{sessionId}");

    public Task<List<AttendanceReportItem>?> GetReportAsync(string unitId, DateTime? from, DateTime? to)
    {
        var url = $"api/attendance/report/{unitId}";
        var queryParams = new List<string>();
        if (from.HasValue) queryParams.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) queryParams.Add($"to={to.Value:yyyy-MM-dd}");
        if (queryParams.Count > 0) url += "?" + string.Join("&", queryParams);
        return _http.GetFromJsonAsync<List<AttendanceReportItem>>(url);
    }
}
