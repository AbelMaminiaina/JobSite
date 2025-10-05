using JobSite.Application.DTOs.Auth;
using JobSite.Application.DTOs.Company;
using JobSite.Application.DTOs.Job;
using JobSite.Application.DTOs.Review;
using JobSite.Application.Interfaces;
using JobSite.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace JobSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICompanyService _companyService;
    private readonly IJobService _jobService;
    private readonly IReviewService _reviewService;

    public SeedController(
        IAuthService authService,
        ICompanyService companyService,
        IJobService jobService,
        IReviewService reviewService)
    {
        _authService = authService;
        _companyService = companyService;
        _jobService = jobService;
        _reviewService = reviewService;
    }

    [HttpPost("seed-all")]
    public async Task<ActionResult> SeedAll()
    {
        try
        {
            // 1. Create Users
            var adminUser = await _authService.RegisterAsync(new RegisterDto
            {
                Email = "admin@jobsite.com",
                Password = "Admin@123",
                FirstName = "Admin",
                LastName = "User",
                Role = UserRole.Admin
            });

            var recruiterUser = await _authService.RegisterAsync(new RegisterDto
            {
                Email = "recruiter@jobsite.com",
                Password = "Recruiter@123",
                FirstName = "Recruiter",
                LastName = "User",
                Role = UserRole.Recruiter
            });

            var candidateUser = await _authService.RegisterAsync(new RegisterDto
            {
                Email = "candidate@jobsite.com",
                Password = "Candidate@123",
                FirstName = "John",
                LastName = "Doe",
                Role = UserRole.Candidate
            });

            // 2. Create Companies
            var companies = new List<CompanyDto>();

            var hays = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Hays France",
                Industry = "Services d'assistance informatique",
                Location = "Paris, France",
                Description = "Leader mondial du recrutement spécialisé",
                Website = "https://www.hays.fr"
            });
            companies.Add(hays);

            var qualnet = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "QualNet (Groupe RELYENS)",
                Industry = "Services d'assurance",
                Location = "Bourges, France",
                Description = "Expert en solutions digitales pour l'assurance",
                Website = "https://www.qualnet.fr"
            });
            companies.Add(qualnet);

            var dassault = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Dassault Systèmes",
                Industry = "Logiciels",
                Location = "Vélizy-Villacoublay, France",
                Description = "Leader mondial des logiciels de conception 3D",
                Website = "https://www.3ds.com"
            });
            companies.Add(dassault);

            var capgemini = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Capgemini",
                Industry = "Conseil en informatique",
                Location = "Paris, France",
                Description = "Leader mondial des services de conseil et de transformation digitale",
                Website = "https://www.capgemini.com"
            });
            companies.Add(capgemini);

            var sopra = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Sopra Steria",
                Industry = "Services informatiques",
                Location = "Paris, France",
                Description = "Leader européen de la transformation numérique",
                Website = "https://www.soprasteria.com"
            });
            companies.Add(sopra);

            var thales = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Thales",
                Industry = "Aéronautique et défense",
                Location = "Paris, France",
                Description = "Acteur mondial des hautes technologies",
                Website = "https://www.thalesgroup.com"
            });
            companies.Add(thales);

            var atos = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Atos",
                Industry = "Services informatiques",
                Location = "Paris, France",
                Description = "Leader international de la transformation digitale",
                Website = "https://www.atos.net"
            });
            companies.Add(atos);

            var orange = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Orange Business Services",
                Industry = "Télécommunications",
                Location = "Paris, France",
                Description = "Solutions digitales et cloud pour les entreprises",
                Website = "https://www.orange-business.com"
            });
            companies.Add(orange);

            var accenture = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Accenture",
                Industry = "Conseil en management",
                Location = "Paris, France",
                Description = "Leader mondial des services professionnels",
                Website = "https://www.accenture.com"
            });
            companies.Add(accenture);

            var airbus = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Airbus",
                Industry = "Aéronautique",
                Location = "Toulouse, France",
                Description = "Leader mondial de l'aéronautique et de l'espace",
                Website = "https://www.airbus.com"
            });
            companies.Add(airbus);

            var bnp = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "BNP Paribas",
                Industry = "Banque",
                Location = "Paris, France",
                Description = "Leader européen des services bancaires",
                Website = "https://www.bnpparibas.com"
            });
            companies.Add(bnp);

            var sg = await _companyService.CreateAsync(new CreateCompanyDto
            {
                Name = "Société Générale",
                Industry = "Banque",
                Location = "Paris, France",
                Description = "Groupe bancaire européen de premier plan",
                Website = "https://www.societegenerale.com"
            });
            companies.Add(sg);

            // 3. Create Jobs
            var jobs = new List<JobDto>();

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Développeur .NET Fullstack JS H/F",
                Description = "Nous recherchons un Développeur confirmé Web FullStack .NET / Vue.JS, en CDI. Ce poste est basé à la Défense (92) et permet du télétravail à hauteur de 2 jours par semaine.\n\nIntégré à l'équipe R&D, vous participez au développement de la suite logicielle.\n- Développer en fullstack (back et front) les produits de la Suite\n- Maintenir et développer les connectivités partenaires (API, SOAP, Webhook)\n- Garantir la qualité de votre code et le respect des bonnes pratiques (Code review)\n- Être force de proposition pour améliorer l'existant (écosystème technique, outils...)",
                Location = "Courbevoie",
                SalaryRange = "50 k € - 55 k €",
                CompanyId = hays.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(30),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Développeur Web .NET / Vue.js H/F",
                Description = "QualNet recherche un développeur Web .NET / Vue.js pour rejoindre notre équipe de développement.\n\nVous travaillerez sur des applications web modernes et innovantes.\n- Développer des applications web avec .NET et Vue.js\n- Participer aux revues de code\n- Collaborer avec l'équipe produit",
                Location = "Vasselay",
                SalaryRange = "",
                CompanyId = qualnet.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(60),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Ingénieur développement front-end - Licence Control [F/H]",
                Description = "Dassault Systèmes recherche un ingénieur développement front-end pour son équipe Licence Control.\n\nVous contribuerez au développement de solutions innovantes pour la gestion des licences logicielles.\n- Développer des interfaces utilisateur modernes avec React\n- Optimiser les performances des applications\n- Travailler en méthode Agile",
                Location = "Vélizy",
                SalaryRange = "",
                CompanyId = dassault.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(45),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Développeur Full Stack Java/Angular H/F",
                Description = "Capgemini recherche un développeur Full Stack Java/Angular pour des projets clients stratégiques.\n\nVous intégrerez une équipe dynamique et participerez à la transformation digitale de nos clients.\n- Développer des applications Java/Spring Boot\n- Créer des interfaces Angular modernes\n- Accompagner les clients dans leurs projets",
                Location = "Paris",
                SalaryRange = "45 k € - 50 k €",
                CompanyId = capgemini.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(20),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Développeur React/Node.js Senior H/F",
                Description = "Sopra Steria recherche un développeur React/Node.js senior pour renforcer son équipe à Lyon.\n\nVous interviendrez sur des projets d'envergure dans le secteur bancaire et financier.\n- Développer des applications full-stack avec React et Node.js\n- Mentorer les développeurs juniors\n- Définir l'architecture technique",
                Location = "Lyon",
                SalaryRange = "55 k € - 65 k €",
                CompanyId = sopra.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(25),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Ingénieur Logiciel Embarqué C++ H/F",
                Description = "Thales recrute un ingénieur logiciel embarqué pour ses systèmes aéronautiques.\n\nVous travaillerez sur des systèmes critiques pour l'aviation civile et militaire.\n- Développer des logiciels embarqués en C++\n- Tester et valider les systèmes\n- Respecter les normes aéronautiques",
                Location = "Toulouse",
                SalaryRange = "48 k € - 58 k €",
                CompanyId = thales.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(15),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "DevOps Engineer H/F",
                Description = "Atos recherche un DevOps Engineer pour accompagner la transformation cloud de ses clients.\n\nVous mettrez en place des pipelines CI/CD et automatiserez les déploiements.\n- Gérer les infrastructures cloud (AWS, Azure)\n- Automatiser les déploiements avec Terraform\n- Mettre en place des outils de monitoring",
                Location = "Lille",
                SalaryRange = "",
                CompanyId = atos.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(35),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Architecte Solution Cloud H/F",
                Description = "Orange Business Services recherche un architecte solution cloud pour concevoir des architectures innovantes.\n\nVous accompagnerez les grands comptes dans leur transition cloud.\n- Concevoir des architectures cloud multi-plateformes\n- Accompagner les clients dans leurs choix techniques\n- Assurer la veille technologique",
                Location = "Nantes",
                SalaryRange = "60 k € - 70 k €",
                CompanyId = orange.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(18),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Consultant Cybersécurité H/F",
                Description = "Accenture recrute un consultant cybersécurité pour accompagner ses clients dans la sécurisation de leurs SI.\n\nVous interviendrez sur des audits de sécurité et des projets de transformation.\n- Réaliser des audits de sécurité\n- Conseiller les clients sur les bonnes pratiques\n- Mettre en place des solutions de sécurité",
                Location = "Paris",
                SalaryRange = "52 k € - 62 k €",
                CompanyId = accenture.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(22),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Développeur Python Data Engineer H/F",
                Description = "Airbus recherche un Data Engineer Python pour exploiter les données de production.\n\nVous construirez des pipelines de données et des solutions analytiques.\n- Développer des pipelines de données avec Python\n- Optimiser les performances des requêtes\n- Créer des visualisations de données",
                Location = "Toulouse",
                SalaryRange = "50 k € - 60 k €",
                CompanyId = airbus.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(28),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Développeur Full Stack .NET/Angular H/F",
                Description = "BNP Paribas recherche un développeur Full Stack pour ses applications bancaires.\n\nVous développerez des solutions innovantes pour les clients du groupe.\n- Développer des applications .NET Core\n- Créer des interfaces Angular\n- Participer aux cérémonies Agile",
                Location = "Paris",
                SalaryRange = "55 k € - 65 k €",
                CompanyId = bnp.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(40),
                Status = JobStatus.Open
            }));

            jobs.Add(await _jobService.CreateAsync(new CreateJobDto
            {
                Title = "Lead Developer Java/Spring Boot H/F",
                Description = "Société Générale recrute un Lead Developer Java pour piloter une équipe de développement.\n\nVous serez en charge de l'architecture et du développement d'applications stratégiques.\n- Diriger une équipe de développeurs\n- Définir l'architecture des applications\n- Développer avec Java/Spring Boot\n- Assurer la qualité du code",
                Location = "Paris",
                SalaryRange = "65 k € - 75 k €",
                CompanyId = sg.Id,
                ExpirationDate = DateTime.UtcNow.AddDays(12),
                Status = JobStatus.Open
            }));

            // 4. Create Reviews (using candidate user)
            await _reviewService.CreateAsync(new CreateReviewDto
            {
                CompanyId = hays.Id,
                Rating = 4,
                Comment = "Bonne expérience - Entreprise dynamique avec de belles opportunités de développement professionnel"
            }, candidateUser.UserId);

            await _reviewService.CreateAsync(new CreateReviewDto
            {
                CompanyId = dassault.Id,
                Rating = 4,
                Comment = "Excellent environnement - Technologies de pointe et équipe compétente, très bon cadre de travail"
            }, candidateUser.UserId);

            await _reviewService.CreateAsync(new CreateReviewDto
            {
                CompanyId = capgemini.Id,
                Rating = 4,
                Comment = "Projets intéressants - Diversité des projets et bon accompagnement, management à l'écoute"
            }, candidateUser.UserId);

            return Ok(new
            {
                message = "Database seeded successfully!",
                users = 3,
                companies = companies.Count,
                jobs = jobs.Count,
                reviews = 3,
                credentials = new
                {
                    admin = new { email = "admin@jobsite.com", password = "Admin@123" },
                    recruiter = new { email = "recruiter@jobsite.com", password = "Recruiter@123" },
                    candidate = new { email = "candidate@jobsite.com", password = "Candidate@123" }
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while seeding the database.", error = ex.Message });
        }
    }

    [HttpDelete("clear-all")]
    public async Task<ActionResult> ClearAll()
    {
        try
        {
            // This would require additional methods in your services to clear all data
            // For now, return a message
            return Ok(new { message = "To clear all data, drop the database collections manually or implement clear methods in your services." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while clearing the database.", error = ex.Message });
        }
    }
}
