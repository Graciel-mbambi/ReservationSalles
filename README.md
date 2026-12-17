# Système de réservation de salles et d'équipements

Application console en C# qui permet aux étudiants de réserver des salles d'étude et de l'équipement informatique (portables, projecteurs). Un gestionnaire valide ou refuse les réservations et s'occupe de la remise et du retour du matériel. Un administrateur peut aussi consulter les comptes, les ressources et les statistiques.

Projet réalisé dans le cours **Analyse et conception de système** (enseignante : Naouel Zemmal). Le code suit le diagramme de classes et les 5 diagrammes de séquence de notre document de modélisation UML.

## Fonctionnalités

| # | Fonctionnalité | Acteur | Diagramme de séquence |
|---|---|---|---|
| 1 | Se connecter et réserver une salle | Étudiant | Séquence 1 |
| 2 | Réserver un équipement (avec confirmation optionnelle) | Étudiant | Séquence 2 |
| 3 | Consulter son historique et annuler une réservation | Étudiant | Séquence 3 |
| 4 | Remettre et retourner un équipement, signaler un dommage | Gestionnaire | Séquence 4 |
| 5 | Valider ou refuser les réservations en attente | Gestionnaire | Séquence 5 |
| - | Voir les comptes, salles, équipements et statistiques | Administrateur | Diagramme de classes |

Règles importantes :
- Une nouvelle réservation a toujours le statut `EN_ATTENTE`.
- Une salle ou un équipement est disponible s'il n'a aucune réservation en attente ou validée sur la même période.
- On ne peut pas annuler une réservation qui a déjà commencé.
- Un équipement abîmé passe à l'état `EN_REPARATION` et ne peut plus être réservé.

## Technologies utilisées

- C# 
- .NET 8 (application console)
- Visual Studio 2022 ou VS Code
- Git et GitHub
- Données en mémoire (listes C#) : la classe `BaseDeDonnees` simule la base de données

## Installation et exécution

Prérequis : avoir le [SDK .NET 8](https://dotnet.microsoft.com/download) installé.

```bash
# 1. Cloner le dépôt
git clone https://github.com/Graciel-mbambi/ReservationSalles.git

# 2. Aller dans le dossier du projet
cd ReservationSalles

# 3. Lancer l'application
dotnet run
```

Avec Visual Studio : ouvrir `ReservationSalles.csproj`, puis appuyer sur **F5**.

## Comptes de test

| Rôle | Courriel | Mot de passe |
|---|---|---|
| Étudiant | graciel@college.ca | 1234 |
| Étudiant | nada@college.ca | 1234 |
| Gestionnaire | gestion@college.ca | 1234 |
| Administrateur | admin@college.ca | 1234 |

Des réservations sont déjà créées au démarrage : une réservation en attente (pour tester la validation), une réservation de salle validée (pour tester l'annulation) et un portable déjà remis (pour tester le retour).

## Structure du projet

```
ReservationSalles/
├── Program.cs                          Point d'entrée
├── Modeles/                            Classes du diagramme de classes
│   ├── Utilisateur.cs, Etudiant.cs, Gestionnaire.cs, Administrateur.cs
│   ├── Ressource.cs, Salle.cs, Equipement.cs
│   ├── Reservation.cs, Notification.cs
│   └── StatutReservation.cs, EtatEquipement.cs
├── Donnees/BaseDeDonnees.cs            Base de données simulée
├── Interface/Interface.cs              Connexion et menus
├── Sequence1_ReserverSalle/
├── Sequence2_ReserverEquipement/
├── Sequence3_AnnulerReservation/
├── Sequence4_RetournerEquipement/
└── Sequence5_ValiderReservations/
```

Les classes `Etudiant`, `Gestionnaire`, `Reservation` et `Interface` sont des classes `partial` : chaque dossier `SequenceX` contient les méthodes qui correspondent à son diagramme de séquence. Comme ça, chaque membre de l'équipe travaille dans ses propres fichiers.

## Lien avec la conception

Les noms des classes et des méthodes sont les mêmes que dans nos diagrammes : `Authentifier`, `ConsulterDisponibiliteSalles`, `VerifierDisponibilite`, `ReserverSalle`, `ReserverEquipement`, `ConsulterHistorique`, `AnnulerReservation`, `Annuler`, `RechercherReservation`, `EnregistrerRetour`, `SignalerEquipementEndommage`, `ChangerEtat`, `ConsulterReservationsEnAttente`, `ValiderReservation`, `Valider`, `Refuser`, `Envoyer`. Les commentaires dans le code indiquent les numéros d'étapes des diagrammes de séquence.

## Équipe

| Membre | Partie développée |
|---|---|
| Graciel Mbambi | Structure du projet, connexion, séquence 1 (réserver une salle), README |
| Nada Younes | Séquence 2 (réserver un équipement) |
| Arame Diop | Séquence 3 (annuler une réservation) |
| Sarah Ramdane Cherif | Séquence 4 (retourner un équipement) et séquence 5 (valider ou refuser) |
