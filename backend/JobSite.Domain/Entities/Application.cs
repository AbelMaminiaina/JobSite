using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JobSite.Domain.Entities;

public class Application
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("jobId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string JobId { get; set; } = string.Empty;

    [BsonElement("applicationDate")]
    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

    [BsonElement("status")]
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    [BsonElement("coverLetter")]
    public string CoverLetter { get; set; } = string.Empty;

    [BsonElement("resumeUrl")]
    public string? ResumeUrl { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
