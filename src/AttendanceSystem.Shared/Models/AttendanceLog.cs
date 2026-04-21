using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceSystem.Shared.Models;

public enum AttendanceStatus
{
    OnTime,
    Late,
    Absent
}

public class AttendanceLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("sessionId")]
    public string SessionId { get; set; } = null!;

    [BsonElement("studentId")]
    public string StudentId { get; set; } = null!;

    [BsonElement("cardUid")]
    public string CardUid { get; set; } = null!;

    [BsonElement("scanTime")]
    public DateTime ScanTime { get; set; }

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public AttendanceStatus Status { get; set; }

    [BsonElement("roomId")]
    public string RoomId { get; set; } = null!;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
