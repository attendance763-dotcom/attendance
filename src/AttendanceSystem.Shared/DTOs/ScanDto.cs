namespace AttendanceSystem.Shared.DTOs;

public class ScanRequest
{
    public string CardUid { get; set; } = null!;
    public string ReaderKey { get; set; } = null!;
    public DateTime ScanTime { get; set; }
}

public class ScanResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string? StudentName { get; set; }
    public string? Status { get; set; }
}

public class AttendanceReportItem
{
    public string StudentNumber { get; set; } = null!;
    public string StudentName { get; set; } = null!;
    public string UnitCode { get; set; } = null!;
    public string UnitName { get; set; } = null!;
    public DateTime SessionDate { get; set; }
    public DateTime? ScanTime { get; set; }
    public string Status { get; set; } = null!;
}
