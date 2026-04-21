using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace AttendanceSystem.Dashboard.Services;

public class AuthState
{
    public bool IsAuthenticated { get; set; }
    public string? Role { get; set; }
    public string? Token { get; set; }
}
