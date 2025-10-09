# Configuration de l'authentification Google OAuth

Ce guide vous aidera à configurer l'authentification Google OAuth pour votre application.

## Étape 1 : Créer un projet Google Cloud

1. Accédez à la [Console Google Cloud](https://console.cloud.google.com/)
2. Créez un nouveau projet ou sélectionnez un projet existant
3. Activez l'API Google+ pour votre projet

## Étape 2 : Créer des identifiants OAuth 2.0

1. Dans la console Google Cloud, allez dans **APIs & Services** > **Credentials**
2. Cliquez sur **Create Credentials** > **OAuth client ID**
3. Sélectionnez **Web application** comme type d'application
4. Configurez les paramètres :
   - **Name** : JobSite OAuth Client (ou un nom de votre choix)
   - **Authorized JavaScript origins** :
     - `http://localhost:5173` (pour le développement frontend)
   - **Authorized redirect URIs** :
     - `http://localhost:5173`
5. Cliquez sur **Create**
6. Copiez le **Client ID** généré

## Étape 3 : Configurer le Backend (.NET)

1. Ouvrez le fichier `backend/JobSite.API/appsettings.json`
2. Remplacez `YOUR_GOOGLE_CLIENT_ID_HERE` par votre Client ID :

```json
"GoogleAuth": {
  "ClientId": "VOTRE_CLIENT_ID_GOOGLE.apps.googleusercontent.com"
}
```

## Étape 4 : Configurer le Frontend (React)

1. Ouvrez le fichier `frontend/.env`
2. Remplacez `YOUR_GOOGLE_CLIENT_ID_HERE` par votre Client ID :

```env
VITE_GOOGLE_CLIENT_ID=VOTRE_CLIENT_ID_GOOGLE.apps.googleusercontent.com
```

## Étape 5 : Utiliser le composant GoogleLoginButton

Pour ajouter le bouton de connexion Google à votre page de connexion :

```tsx
import GoogleLoginButton from '../components/GoogleLoginButton';

function LoginPage() {
  const handleGoogleLoginSuccess = (response) => {
    console.log('Connexion réussie:', response);
    // Rediriger l'utilisateur ou mettre à jour l'état de l'application
  };

  const handleGoogleLoginError = () => {
    console.error('Erreur de connexion Google');
    // Afficher un message d'erreur
  };

  return (
    <div>
      <h1>Connexion</h1>
      <GoogleLoginButton
        onSuccess={handleGoogleLoginSuccess}
        onError={handleGoogleLoginError}
      />
    </div>
  );
}
```

## Fonctionnalités implémentées

### Backend
- ✅ Entité User mise à jour avec support OAuth (GoogleId, AuthProvider, ProfilePictureUrl)
- ✅ Package Google.Apis.Auth installé
- ✅ Service AuthService avec méthode GoogleLoginAsync
- ✅ Endpoint API `/api/auth/google-login`
- ✅ Validation du token Google ID
- ✅ Création automatique de compte pour les nouveaux utilisateurs
- ✅ Association de compte Google aux utilisateurs existants

### Frontend
- ✅ Package @react-oauth/google installé
- ✅ GoogleOAuthProvider configuré dans main.tsx
- ✅ Composant GoogleLoginButton créé
- ✅ Service API mis à jour avec méthode googleLogin
- ✅ Configuration via variables d'environnement

## Tester l'authentification

1. Démarrez le backend :
   ```bash
   cd backend/JobSite.API
   dotnet run
   ```

2. Démarrez le frontend :
   ```bash
   cd frontend
   npm run dev
   ```

3. Accédez à votre page de connexion et cliquez sur le bouton Google

## Notes importantes

- Le token Google ID est validé côté serveur pour garantir la sécurité
- Les nouveaux utilisateurs sont automatiquement créés avec le rôle "Candidate"
- Les utilisateurs existants peuvent lier leur compte Google
- L'URL de la photo de profil Google est stockée dans la base de données

## Dépannage

### Erreur "Invalid Client ID"
- Vérifiez que le Client ID est correctement configuré dans les deux fichiers (.env et appsettings.json)
- Assurez-vous que les origines autorisées incluent votre URL de développement

### Le bouton Google ne s'affiche pas
- Vérifiez que la variable d'environnement VITE_GOOGLE_CLIENT_ID est définie
- Redémarrez le serveur de développement après avoir modifié le fichier .env

### Erreur "Google authentication failed"
- Vérifiez que l'API Google+ est activée dans votre projet Google Cloud
- Vérifiez les logs côté serveur pour plus de détails
