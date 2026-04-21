using System.Net.Http.Json;
using AttendanceSystem.Shared.DTOs;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Data.Sqlite;

namespace AttendanceSystem.ReaderAgent;

public class ReaderAgentService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl;
    private readonly string _readerKey;
    private readonly string _dbPath;
    private HubConnection? _hubConnection;

    public ReaderAgentService(string apiBaseUrl, string readerKey)
    {
        _apiBaseUrl = apiBaseUrl.TrimEnd('/');
        _readerKey = readerKey;
        _dbPath = Path.Combine(AppContext.BaseDirectory, "offline_cache.db");
        _httpClient = new HttpClient { BaseAddress = new Uri(_apiBaseUrl) };

        InitializeLocalDb();
    }

    private void InitializeLocalDb()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS PendingScans (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CardUid TEXT NOT NULL,
                ScanTime TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            )";
        cmd.ExecuteNonQuery();
    }

    public async Task ConnectSignalRAsync()
    {
        _hubConnection = new HubConnectionBuilder()
            .WithUrl($"{_apiBaseUrl}/hubs/attendance")
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<object>("AttendanceRecorded", scanResult =>
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  [Live] {scanResult}");
            Console.ResetColor();
        });

        try
        {
            await _hubConnection.StartAsync();
            Console.WriteLine("[SignalR] Connected to attendance hub.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SignalR] Could not connect: {ex.Message}");
        }
    }

    public async Task<ScanResponse> ProcessCardScanAsync(string cardUid)
    {
        var request = new ScanRequest
        {
            CardUid = cardUid,
            ReaderKey = _readerKey,
            ScanTime = DateTime.UtcNow
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/attendance/scan", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ScanResponse>();
                return result ?? new ScanResponse { Success = false, Message = "Empty response from server." };
            }

            return new ScanResponse { Success = false, Message = $"Server error: {response.StatusCode}" };
        }
        catch (HttpRequestException)
        {
            // Network is down — cache locally
            CacheOfflineScan(cardUid, request.ScanTime);
            return new ScanResponse
            {
                Success = true,
                Message = "Scan cached offline. Will sync when connection is restored."
            };
        }
    }

    private void CacheOfflineScan(string cardUid, DateTime scanTime)
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT INTO PendingScans (CardUid, ScanTime, CreatedAt) VALUES (@uid, @time, @created)";
        cmd.Parameters.AddWithValue("@uid", cardUid);
        cmd.Parameters.AddWithValue("@time", scanTime.ToString("O"));
        cmd.Parameters.AddWithValue("@created", DateTime.UtcNow.ToString("O"));
        cmd.ExecuteNonQuery();
    }

    public async Task SyncPendingScansAsync()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        using var selectCmd = connection.CreateCommand();
        selectCmd.CommandText = "SELECT Id, CardUid, ScanTime FROM PendingScans ORDER BY Id";
        using var reader = selectCmd.ExecuteReader();

        var synced = new List<long>();

        while (reader.Read())
        {
            var id = reader.GetInt64(0);
            var cardUid = reader.GetString(1);
            var scanTime = DateTime.Parse(reader.GetString(2));

            var request = new ScanRequest
            {
                CardUid = cardUid,
                ReaderKey = _readerKey,
                ScanTime = scanTime
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/attendance/scan", request);
                if (response.IsSuccessStatusCode)
                {
                    synced.Add(id);
                    Console.WriteLine($"  [Sync] Synced offline scan: {cardUid}");
                }
            }
            catch
            {
                break; // Still offline, stop trying
            }
        }

        // Delete synced records
        if (synced.Count > 0)
        {
            using var deleteCmd = connection.CreateCommand();
            deleteCmd.CommandText = $"DELETE FROM PendingScans WHERE Id IN ({string.Join(",", synced)})";
            deleteCmd.ExecuteNonQuery();
            Console.WriteLine($"  [Sync] {synced.Count} offline scans synced successfully.");
        }
    }

    public int GetPendingScanCount()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM PendingScans";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
