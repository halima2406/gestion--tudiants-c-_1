# Gestion des Étudiants - Architecture MVC

## 🎓 Description

Application console en C# pour gérer des étudiants, leurs notes et calculer des statistiques de classe.

## 🏗️ Architecture MVC

```
GestionEtudiants/
│
├── Entities/                   ← MODÈLES
│   └── Etudiant.cs            (Propriétés + Appréciation)
│
├── Services/                   ← LOGIQUE MÉTIER
│   └── EtudiantService.cs     (Ajout, suppression, recherche, calculs)
│
├── Controllers/                ← ORCHESTRATION
│   └── EtudiantController.cs  (Gestion des flux)
│
├── Views/                      ← PRÉSENTATION
│   ├── MenuView.cs            (Affichage menu)
│   └── EtudiantView.cs        (Affichage étudiants)
│
└── Program.cs                  ← POINT D'ENTRÉE
```

## 📋 Fonctionnalités

1. **Ajouter un étudiant** - Créer un nouvel étudiant (nom, prénom)
2. **Afficher les étudiants** - Liste complète avec notes et appréciations
3. **Ajouter une note** - Attribuer une note à un étudiant
4. **Afficher notes + appréciation** - Détail d'un étudiant spécifique
5. **Supprimer un étudiant** - Retirer un étudiant de la liste
6. **Meilleur étudiant** - Trouver l'étudiant avec la meilleure note
7. **Moyenne de la classe** - Calculer la moyenne générale
8. **Quitter** - Fermer l'application

## 🎯 Système d'appréciation

- **16-20** : Très Bien
- **14-16** : Bien
- **12-14** : Assez Bien
- **10-12** : Passable
- **0-10** : Insuffisant

## 🚀 Exécution

```bash
dotnet run
```

## ✨ Points techniques

- Architecture MVC complète
- Code débutant (pas de LINQ complexe)
- Séparation des responsabilités
- Principe Open/Close
- Calculs statistiques (moyenne, maximum)
- Système d'appréciation automatique

## 📊 Exemple d'utilisation

1. Ajoutez des étudiants
2. Ajoutez leurs notes
3. Consultez le meilleur étudiant
4. Calculez la moyenne de la classe

## 🎓 Concepts C# utilisés

- Classes et objets
- Namespaces
- Collections (List<T>)
- Boucles foreach
- Conditions if/else
- Méthodes avec retour
- Architecture MVC
