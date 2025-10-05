namespace JobSite.Infrastructure.Configuration;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string UsersCollectionName { get; set; } = "users";
    public string CompaniesCollectionName { get; set; } = "companies";
    public string JobsCollectionName { get; set; } = "jobs";
    public string ApplicationsCollectionName { get; set; } = "applications";
    public string ReviewsCollectionName { get; set; } = "reviews";
}
