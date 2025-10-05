# Seed Data Documentation

## Overview
Ce document explique comment utiliser l'endpoint de seed pour peupler la base de données avec des données de test.

## Endpoint de Seed

### POST /api/seed/seed-all
Crée toutes les données de test dans la base de données MongoDB.

**URL:** `http://localhost:<port>/api/seed/seed-all`

**Méthode:** POST

**Authentification:** Non requise

## Données Créées

### 1. Utilisateurs (3)
- **Admin**
  - Email: `admin@jobsite.com`
  - Password: `Admin@123`
  - Rôle: Admin

- **Recruiter**
  - Email: `recruiter@jobsite.com`
  - Password: `Recruiter@123`
  - Rôle: Recruiter

- **Candidate**
  - Email: `candidate@jobsite.com`
  - Password: `Candidate@123`
  - Rôle: Candidate

### 2. Entreprises (12)
- Hays France
- QualNet (Groupe RELYENS)
- Dassault Systèmes
- Capgemini
- Sopra Steria
- Thales
- Atos
- Orange Business Services
- Accenture
- Airbus
- BNP Paribas
- Société Générale

### 3. Offres d'emploi (12)
Chaque entreprise a au moins une offre d'emploi avec :
- Titre du poste
- Description détaillée
- Localisation
- Fourchette salariale (si disponible)
- Date d'expiration
- Statut : Open

### 4. Avis (3)
3 avis créés par l'utilisateur candidate pour différentes entreprises.

## Comment Utiliser

### 1. Avec cURL
```bash
curl -X POST http://localhost:5000/api/seed/seed-all
```

### 2. Avec PowerShell
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/seed/seed-all" -Method Post
```

### 3. Avec Swagger UI
1. Démarrer l'API : `dotnet run` dans le dossier JobSite.API
2. Ouvrir Swagger UI : `http://localhost:<port>/swagger`
3. Trouver l'endpoint `/api/seed/seed-all`
4. Cliquer sur "Try it out"
5. Cliquer sur "Execute"

### 4. Avec Postman
1. Créer une nouvelle requête POST
2. URL : `http://localhost:5000/api/seed/seed-all`
3. Cliquer sur "Send"

## Réponse de Succès

```json
{
  "message": "Database seeded successfully!",
  "users": 3,
  "companies": 12,
  "jobs": 12,
  "reviews": 3,
  "credentials": {
    "admin": {
      "email": "admin@jobsite.com",
      "password": "Admin@123"
    },
    "recruiter": {
      "email": "recruiter@jobsite.com",
      "password": "Recruiter@123"
    },
    "candidate": {
      "email": "candidate@jobsite.com",
      "password": "Candidate@123"
    }
  }
}
```

## Réponse d'Erreur

```json
{
  "message": "An error occurred while seeding the database.",
  "error": "Error details..."
}
```

## Nettoyer la Base de Données

### DELETE /api/seed/clear-all
Pour nettoyer la base de données, vous pouvez :

1. **Option 1 - Via MongoDB Compass:**
   - Ouvrir MongoDB Compass
   - Se connecter à `mongodb://localhost:27017`
   - Sélectionner la base de données `JobSiteDB`
   - Supprimer toutes les collections

2. **Option 2 - Via MongoDB Shell:**
```bash
mongosh
use JobSiteDB
db.users.deleteMany({})
db.companies.deleteMany({})
db.jobs.deleteMany({})
db.applications.deleteMany({})
db.reviews.deleteMany({})
```

3. **Option 3 - Supprimer toute la base:**
```bash
mongosh
use JobSiteDB
db.dropDatabase()
```

## Ordre d'Exécution

L'endpoint de seed crée les données dans cet ordre :
1. Utilisateurs (Admin, Recruiter, Candidate)
2. Entreprises (12 entreprises)
3. Offres d'emploi (12 jobs liés aux entreprises)
4. Avis (3 reviews créés par le candidate)

## Notes Importantes

⚠️ **Attention:**
- Ne pas utiliser ces données en production
- Les mots de passe sont simples et à usage de test uniquement
- Exécuter le seed plusieurs fois créera des doublons
- Nettoyer la base de données avant de re-seeder pour éviter les doublons

## Intégration avec le Frontend

Les données de seed correspondent exactement aux données mockées dans le frontend React :
- Mêmes entreprises
- Mêmes offres d'emploi
- Même structure de données

Vous pouvez maintenant modifier le frontend pour consommer l'API au lieu des données statiques.

## Prochaines Étapes

1. Démarrer MongoDB : `mongod`
2. Démarrer l'API : `dotnet run` dans JobSite.API
3. Exécuter le seed : POST `http://localhost:5000/api/seed/seed-all`
4. Tester les autres endpoints avec les credentials fournis
5. Modifier le frontend pour consommer l'API

## Endpoints Disponibles Après le Seed

- `POST /api/auth/login` - Se connecter avec les credentials
- `GET /api/companies` - Lister toutes les entreprises
- `GET /api/jobs` - Lister toutes les offres d'emploi
- `GET /api/jobs/{id}` - Obtenir les détails d'une offre
- Et tous les autres endpoints documentés dans le README principal
