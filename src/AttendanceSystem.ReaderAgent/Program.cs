using AttendanceSystem.ReaderAgent;

Console.WriteLine("========================================");
Console.WriteLine("  Attendance System - RFID Reader Agent  ");
Console.WriteLine("========================================");
Console.WriteLine();

// Configuration — in production, load from config file
var apiBaseUrl = Environment.GetEnvironmentVariable("ATTENDANCE_API_URL") ?? "https://localhost:5001";
var readerKey = Environment.GetEnvironmentVariable("READER_KEY") ?? "ROOM-A1-001";

Console.WriteLine($"API Server : {apiBaseUrl}");
Console.WriteLine($"Reader Key : {readerKey}");
Console.WriteLine();

var agent = new ReaderAgentService(apiBaseUrl, readerKey);

// Connect SignalR for live updates
await agent.ConnectSignalRAsync();

// Sync any pending offline scans
var pending = agent.GetPendingScanCount();
if (pending > 0)
{
    Console.WriteLine($"Found {pending} offline scans. Syncing...");
    await agent.SyncPendingScansAsync();
}

Console.WriteLine();
Console.WriteLine("Reader is active. Waiting for card scans...");
Console.WriteLine("(Type a card UID manually to simulate, or connect RFID reader)");
Console.WriteLine("(Type 'quit' to exit)");
Console.WriteLine();

// Main loop: read card UIDs from stdin (RFID readers in keyboard-emulation mode
// send the UID as keystrokes followed by Enter)
while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input)) continue;
    if (input.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;
    if (input.Equals("sync", StringComparison.OrdinalIgnoreCase))
    {
        await agent.SyncPendingScansAsync();
        continue;
    }
    if (input.Equals("status", StringComparison.OrdinalIgnoreCase))
    {
        var count = agent.GetPendingScanCount();
        Console.WriteLine($"  Pending offline scans: {count}");
        continue;
    }

    // Process the card scan
    var result = await agent.ProcessCardScanAsync(input);

    if (result.Success)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  OK: {result.StudentName ?? "OK"} - {result.Message}");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  FAIL: {result.Message}");
    }
    Console.ResetColor();
}

Console.WriteLine("Reader agent stopped.");
