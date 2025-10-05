#!/bin/bash

# Récupérer le message de commit et l'URL du repository
COMMIT_MESSAGE="$1"
REPO_URL="$2"

# Vérifier si les arguments sont fournis
if [ -z "$COMMIT_MESSAGE" ] || [ -z "$REPO_URL" ]; then
    echo "Usage: bash setup-git.sh <commit_message> <repository_url>"
    echo "Exemple: bash setup-git.sh 'first commit' 'https://github.com/AbelMaminiaina/JobSite.git'"
    exit 1
fi

git init
git add README.md
git commit -m "$COMMIT_MESSAGE"
git branch -M main
git remote add origin "$REPO_URL"
git push -u origin main
