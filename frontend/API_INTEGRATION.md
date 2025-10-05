# Intégration API Frontend - Backend

## ✅ Ce qui a été fait

### 1. Service API (`src/services/api.ts`)
- Service centralisé pour tous les appels API
- Gestion de l'authentification JWT
- Endpoints pour Jobs, Companies, Auth, Applications, Reviews
- Base URL: `http://localhost:5135/api`

### 2. Hook personnalisé (`src/hooks/useJobs.ts`)
- Hook React pour charger les jobs et entreprises
- Gestion du state (loading, error)
- Fusion automatique des données jobs + entreprises

### 3. Mappers (`src/utils/mappers.ts`)
- Conversion des données API → Format Frontend
- Extraction automatique des qualifications depuis la description
- Calcul du temps écoulé depuis publication
- Génération des infos d'entreprise

### 4. Types partagés (`src/types/job.ts`)
- Type `Job` utilisé dans tout le frontend
- Structure commune pour JobCard, JobDetail, JobList

### 5. Composants mis à jour
- ✅ `JobList.tsx` - Utilise maintenant `useJobs()` hook
- ✅ `JobCard.tsx` - Importé type depuis `types/job`
- ✅ `JobDetail.tsx` - Importé type depuis `types/job`

## 🚀 Comment tester

### 1. Backend (déjà démarré)
```bash
cd backend/JobSite.API
dotnet run
```
API disponible sur: `http://localhost:5135`
Swagger UI: `http://localhost:5135/swagger`

### 2. Frontend
```bash
cd frontend
npm run dev
```
Frontend disponible sur: `http://localhost:5173`

## 📊 Données disponibles

### Utilisateurs
- **Admin:** admin@jobsite.com / Admin@123
- **Recruiter:** recruiter@jobsite.com / Recruiter@123
- **Candidate:** candidate@jobsite.com / Candidate@123

### Données créées
- 12 entreprises
- 12 offres d'emploi
- 3 avis d'entreprises

## 🔄 Flux de données

```
API Backend (MongoDB)
     ↓
api.getJobs() / api.getCompanies()
     ↓
useJobs() hook
     ↓
mapApiJobToFrontend()
     ↓
JobList → JobCard / JobDetail
```

## 📝 Prochaines étapes

### À implémenter :
1. **Authentification UI**
   - Page de login
   - Stockage du token JWT
   - Routes protégées

2. **Recherche et filtres**
   - Utiliser `searchQuery` et `location` props
   - Appeler `api.searchJobs()`

3. **Postuler à une offre**
   - Bouton "Postuler" fonctionnel
   - Appeler `api.createApplication(jobId)`

4. **Gestion d'erreurs**
   - Meilleure UX pour les erreurs réseau
   - Messages d'erreur détaillés

## 🐛 Résolution de problèmes

### CORS Errors
Le backend est configuré pour accepter:
- `http://localhost:3000`
- `http://localhost:4200`
- `http://localhost:5173`

### API ne répond pas
Vérifier que MongoDB est démarré:
```bash
mongod
```

Vérifier que l'API est démarrée:
```bash
curl http://localhost:5135/api/jobs
```

## 📁 Structure des fichiers créés

```
frontend/
├── src/
│   ├── services/
│   │   └── api.ts              # Service API centralisé
│   ├── hooks/
│   │   └── useJobs.ts          # Hook pour charger les jobs
│   ├── utils/
│   │   └── mappers.ts          # Mappers API → Frontend
│   ├── types/
│   │   └── job.ts              # Types TypeScript
│   └── components/
│       ├── JobList.tsx         # Mis à jour pour utiliser l'API
│       ├── JobCard.tsx         # Mis à jour avec types partagés
│       └── JobDetail.tsx       # Mis à jour avec types partagés
```

## ✨ Fonctionnalités actuelles

- ✅ Chargement des offres depuis l'API
- ✅ Affichage dynamique des entreprises
- ✅ Détails complets de chaque offre
- ✅ Gestion du loading state
- ✅ Gestion des erreurs
- ✅ Sélection automatique de la première offre
- ✅ Scroll vers le haut au changement d'offre

## 🔗 Endpoints API utilisés

- `GET /api/jobs` - Liste des offres
- `GET /api/companies` - Liste des entreprises
- `POST /api/auth/login` - Connexion (à implémenter dans UI)
- `POST /api/applications` - Postuler (à implémenter)

Le frontend est maintenant entièrement intégré avec le backend !
