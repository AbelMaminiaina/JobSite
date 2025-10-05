# JobSite Backend - Clean Architecture Implementation

A comprehensive job site backend API built with ASP.NET Core 8.0 using Clean Architecture principles.

## Architecture Overview

This project follows Clean Architecture with the following layers:

### 1. Domain Layer (`JobSite.Domain`)
- **Entities**: User, Company, Job, Application, Review
- **Enums**: UserRole, JobStatus, ApplicationStatus
- **Interfaces**: IRepository<T>

### 2. Application Layer (`JobSite.Application`)
- **DTOs**: Request/Response objects for all entities
- **Service Interfaces**: Business logic contracts
- **Service Implementations**: Business logic implementation
- **Configuration**: JwtSettings

### 3. Infrastructure Layer (`JobSite.Infrastructure`)
- **Repositories**: MongoDB implementation of IRepository<T>
- **Services**: JWT token generation, password hashing (BCrypt)
- **Configuration**: MongoDbSettings

### 4. API Layer (`JobSite.API`)
- **Controllers**: REST API endpoints
- **Configuration**: Dependency injection, JWT authentication, CORS, Swagger

## Technologies Used

- **.NET 8.0**
- **MongoDB** - NoSQL database
- **MongoDB.Driver** - Official MongoDB .NET driver
- **JWT (JSON Web Tokens)** - Authentication
- **BCrypt.Net-Next** - Password hashing
- **Swagger/Swashbuckle** - API documentation
- **ASP.NET Core Identity** - Authorization

## Project Structure

```
backend/
├── JobSite.Domain/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Company.cs
│   │   ├── Job.cs
│   │   ├── Application.cs
│   │   ├── Review.cs
│   │   ├── UserRole.cs
│   │   ├── JobStatus.cs
│   │   └── ApplicationStatus.cs
│   └── Interfaces/
│       └── IRepository.cs
│
├── JobSite.Application/
│   ├── DTOs/
│   │   ├── Auth/
│   │   │   ├── RegisterDto.cs
│   │   │   ├── LoginDto.cs
│   │   │   └── AuthResponseDto.cs
│   │   ├── Company/
│   │   │   ├── CompanyDto.cs
│   │   │   ├── CreateCompanyDto.cs
│   │   │   └── UpdateCompanyDto.cs
│   │   ├── Job/
│   │   │   ├── JobDto.cs
│   │   │   ├── CreateJobDto.cs
│   │   │   ├── UpdateJobDto.cs
│   │   │   └── JobFilterDto.cs
│   │   ├── Application/
│   │   │   ├── ApplicationDto.cs
│   │   │   ├── CreateApplicationDto.cs
│   │   │   └── UpdateApplicationStatusDto.cs
│   │   ├── Review/
│   │   │   ├── ReviewDto.cs
│   │   │   └── CreateReviewDto.cs
│   │   └── Common/
│   │       └── PagedResultDto.cs
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   ├── ICompanyService.cs
│   │   ├── IJobService.cs
│   │   ├── IApplicationService.cs
│   │   ├── IReviewService.cs
│   │   ├── IJwtTokenService.cs
│   │   └── IPasswordHashService.cs
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── CompanyService.cs
│   │   ├── JobService.cs
│   │   ├── ApplicationService.cs
│   │   └── ReviewService.cs
│   └── Configuration/
│       └── JwtSettings.cs
│
├── JobSite.Infrastructure/
│   ├── Configuration/
│   │   └── MongoDbSettings.cs
│   ├── Repositories/
│   │   └── MongoRepository.cs
│   └── Services/
│       ├── JwtTokenService.cs
│       └── PasswordHashService.cs
│
└── JobSite.API/
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── CompaniesController.cs
    │   ├── JobsController.cs
    │   ├── ApplicationsController.cs
    │   └── ReviewsController.cs
    ├── Program.cs
    ├── appsettings.json
    └── appsettings.Development.json
```

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and receive JWT token

### Companies
- `GET /api/companies` - Get all companies
- `GET /api/companies/{id}` - Get company by ID
- `POST /api/companies` - Create company (Admin/Recruiter only)
- `PUT /api/companies/{id}` - Update company (Admin/Recruiter only)
- `DELETE /api/companies/{id}` - Delete company (Admin only)
- `GET /api/companies/{id}/reviews` - Get company reviews

### Jobs
- `GET /api/jobs` - Get all jobs (paginated)
- `GET /api/jobs/{id}` - Get job by ID
- `GET /api/jobs/search` - Search/filter jobs
- `POST /api/jobs` - Create job (Admin/Recruiter only)
- `PUT /api/jobs/{id}` - Update job (Admin/Recruiter only)
- `DELETE /api/jobs/{id}` - Delete job (Admin/Recruiter only)

### Applications
- `GET /api/applications/{id}` - Get application by ID
- `GET /api/applications/user/{userId}` - Get applications by user
- `GET /api/applications/job/{jobId}` - Get applications by job (Admin/Recruiter only)
- `POST /api/applications` - Create application (Candidate only)
- `PATCH /api/applications/{id}/status` - Update application status (Admin/Recruiter only)
- `DELETE /api/applications/{id}` - Delete application

### Reviews
- `GET /api/reviews/{id}` - Get review by ID
- `GET /api/reviews/company/{companyId}` - Get reviews by company
- `POST /api/reviews` - Create review (Candidate only)
- `DELETE /api/reviews/{id}` - Delete review (Admin only)

## User Roles

- **Candidate**: Can apply for jobs, create reviews
- **Recruiter**: Can create/manage companies and jobs, view applications
- **Admin**: Full access to all resources

## Features Implemented

### Security
- JWT-based authentication
- Role-based authorization
- BCrypt password hashing
- CORS configuration

### Business Logic
- Automatic company rating calculation based on reviews
- Duplicate prevention (one application per job per user, one review per company per user)
- Pagination support for large data sets
- Advanced job filtering and search

### Data Validation
- Request DTOs with data annotations
- Validation for all inputs
- Error handling with appropriate HTTP status codes

### API Documentation
- Swagger/OpenAPI integration
- JWT authentication in Swagger UI
- Comprehensive endpoint descriptions

## Configuration

### appsettings.json

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "JobSiteDB",
    "UsersCollectionName": "users",
    "CompaniesCollectionName": "companies",
    "JobsCollectionName": "jobs",
    "ApplicationsCollectionName": "applications",
    "ReviewsCollectionName": "reviews"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLongForHS256",
    "Issuer": "JobSiteAPI",
    "Audience": "JobSiteClient",
    "ExpirationInMinutes": 1440
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "http://localhost:4200",
      "http://localhost:5173"
    ]
  }
}
```

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- MongoDB (running locally on port 27017 or update connection string)

### Installation

1. Clone the repository
```bash
git clone <repository-url>
cd backend
```

2. Restore packages
```bash
dotnet restore
```

3. Update MongoDB connection string in `appsettings.json` if needed

4. Update JWT secret key in `appsettings.json` (use a strong, random key in production)

5. Build the solution
```bash
dotnet build
```

6. Run the API
```bash
cd JobSite.API
dotnet run
```

7. Access Swagger UI at `https://localhost:<port>` or `http://localhost:<port>`

## Development

### Adding New Features

1. Define entity in `JobSite.Domain/Entities`
2. Create DTOs in `JobSite.Application/DTOs`
3. Define service interface in `JobSite.Application/Interfaces`
4. Implement service in `JobSite.Application/Services`
5. Create controller in `JobSite.API/Controllers`
6. Register services in `Program.cs`

### Running Tests
```bash
dotnet test
```

## NuGet Packages

### JobSite.Domain
- MongoDB.Bson (3.5.0)

### JobSite.Application
- Microsoft.Extensions.Options (9.0.9)

### JobSite.Infrastructure
- MongoDB.Driver (3.5.0)
- BCrypt.Net-Next (4.0.3)
- Microsoft.Extensions.Options (9.0.9)
- Microsoft.IdentityModel.Tokens (8.14.0)
- System.IdentityModel.Tokens.Jwt (8.14.0)

### JobSite.API
- Microsoft.AspNetCore.Authentication.JwtBearer (8.0.11)
- Microsoft.AspNetCore.OpenApi (8.0.19)
- Swashbuckle.AspNetCore (6.6.2)

## Clean Architecture Principles

This project adheres to Clean Architecture principles:

1. **Dependency Rule**: Dependencies point inward. Domain has no dependencies, Application depends on Domain, Infrastructure depends on Application, and API depends on all layers.

2. **Separation of Concerns**: Each layer has a specific responsibility:
   - Domain: Business entities and core logic
   - Application: Use cases and business rules
   - Infrastructure: External concerns (database, external services)
   - API: User interface (REST endpoints)

3. **Testability**: Business logic is isolated and easily testable

4. **Flexibility**: Easy to swap out infrastructure components (e.g., change database from MongoDB to SQL Server)

## License

MIT
