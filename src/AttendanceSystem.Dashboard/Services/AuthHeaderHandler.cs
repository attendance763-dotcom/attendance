using System.Net.Http.Headers;

namespace AttendanceSystem.Dashboard.Services;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly AuthState _authState;

    public AuthHeaderHandler(AuthState authState)
    {
        _authState = authState;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (_authState != null && !string.IsNullOrWhiteSpace(_authState.Token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authState.Token);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AuthHeaderHandler Error: {ex.Message}");
            // Don't fail the request just because auth header setting failed
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
