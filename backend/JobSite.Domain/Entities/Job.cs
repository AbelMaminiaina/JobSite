using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JobSite.Domain.Entities;

public class Job
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("location")]
    public string Location { get; set; } = string.Empty;

    [BsonElement("salaryRange")]
    public string SalaryRange { get; set; } = string.Empty;

    [BsonElement("postedDate")]
    public DateTime PostedDate { get; set; } = DateTime.UtcNow;

    [BsonElement("expirationDate")]
    public DateTime ExpirationDate { get; set; }

    [BsonElement("companyId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CompanyId { get; set; } = string.Empty;

    [BsonElement("status")]
    public JobStatus Status { get; set; } = JobStatus.Open;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
