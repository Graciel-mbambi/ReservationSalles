using System;
using System.Globalization;

namespace ReservationSalles
{
    /// <summary>
    /// L'interface (la console) entre l'utilisateur et le système.
    /// C'est l'objet "Interface" des diagrammes de séquence.
    /// Ce fichier contient la connexion et les menus.
    /// Les écrans de chaque scénario sont dans le dossier de leur diagramme de séquence.
    /// </summary>
    public partial class Interface
    {
        // L'utilisateur présentement connecté (null si personne)
        private Utilisateur utilisateurConnecte = null;

        /// <summary>
        /// Affiche le menu principal jusqu'à ce que l'utilisateur quitte.
        /// </summary>
        public void Demarrer()
        {
            bool continuer = true;

            while (continuer == true)
            {
                Console.WriteLine();
                Console.WriteLine("===== Réservation de salles et d'équipements =====");
                Console.WriteLine("1. Se connecter");
                Console.WriteLine("0. Quitter");
                Console.Write("Votre choix : ");
                string choix = Console.ReadLine();

                if (choix == "1")
                {
                    SeConnecter();

                    if (utilisateurConnecte != null)
                    {
                        AfficherMenuSelonUtilisateur();
                    }
                }
                else if (choix == "0")
                {
                    continuer = false;
                    Console.WriteLine("Au revoir !");
                }
                else
                {
                    Console.WriteLine("Choix invalide.");
                }
            }
        }

        /// <summary>
        /// Demande le courriel et le mot de passe, puis appelle Authentifier.
        /// Séquence 1, étapes 1 à 6 (identifiants corrects) et 24-25 (identifiants incorrects).
        /// </summary>
        private void SeConnecter()
        {
            Console.Write("Courriel : ");
            string courriel = Console.ReadLine();
            Console.Write("Mot de passe : ");
            string motDePasse = Console.ReadLine();

            foreach (Utilisateur utilisateur in BaseDeDonnees.Utilisateurs)
            {
                if (utilisateur.Authentifier(courriel, motDePasse) == true)
                {
                    utilisateurConnecte = utilisateur;
                    Console.WriteLine("Bienvenue " + utilisateur.Nom + " !");
                    return;
                }
            }

            // Alternative : identifiants incorrects
            Console.WriteLine("Erreur : courriel ou mot de passe incorrect.");
        }

        /// <summary>
        /// Affiche le bon menu selon le type d'utilisateur connecté.
        /// On teste Administrateur avant Gestionnaire, car un administrateur est aussi un gestionnaire.
        /// </summary>
        private void AfficherMenuSelonUtilisateur()
        {
            if (utilisateurConnecte is Administrateur)
            {
                MenuGestionnaire((Administrateur)utilisateurConnecte, true);
            }
            else if (utilisateurConnecte is Gestionnaire)
            {
                MenuGestionnaire((Gestionnaire)utilisateurConnecte, false);
            }
            else if (utilisateurConnecte is Etudiant)
            {
                MenuEtudiant((Etudiant)utilisateurConnecte);
            }

            // Quand on sort du menu, on se déconnecte
            utilisateurConnecte = null;
        }

        /// <summary>
        /// Menu de l'étudiant.
        /// </summary>
        private void MenuEtudiant(Etudiant etudiant)
        {
            bool continuer = true;

            while (continuer == true)
            {
                Console.WriteLine();
                Console.WriteLine("----- Menu étudiant -----");
                Console.WriteLine("1. Réserver une salle");
                Console.WriteLine("2. Réserver un équipement");
                Console.WriteLine("3. Annuler une réservation");
                Console.WriteLine("0. Se déconnecter");
                Console.Write("Votre choix : ");
                string choix = Console.ReadLine();

                if (choix == "1")
                {
                    EcranReserverSalle(etudiant);          // Séquence 1
                }
                else if (choix == "2")
                {
                    EcranReserverEquipement(etudiant);     // Séquence 2
                }
                else if (choix == "3")
                {
                    EcranAnnulerReservation(etudiant);     // Séquence 3
                }
                else if (choix == "0")
                {
                    continuer = false;
                }
                else
                {
                    Console.WriteLine("Choix invalide.");
                }
            }
        }

        /// <summary>
        /// Menu du gestionnaire. L'administrateur a les mêmes choix, plus les choix 4 à 7.
        /// </summary>
        private void MenuGestionnaire(Gestionnaire gestionnaire, bool estAdministrateur)
        {
            bool continuer = true;

            while (continuer == true)
            {
                Console.WriteLine();
                if (estAdministrateur == true)
                {
                    Console.WriteLine("----- Menu administrateur -----");
                }
                else
                {
                    Console.WriteLine("----- Menu gestionnaire -----");
                }
                Console.WriteLine("1. Valider ou refuser les réservations en attente");
                Console.WriteLine("2. Remettre un équipement à un étudiant");
                Console.WriteLine("3. Retourner un équipement");
                if (estAdministrateur == true)
                {
                    Console.WriteLine("4. Voir les comptes");
                    Console.WriteLine("5. Voir les salles");
                    Console.WriteLine("6. Voir les équipements");
                    Console.WriteLine("7. Statistiques");
                }
                Console.WriteLine("0. Se déconnecter");
                Console.Write("Votre choix : ");
                string choix = Console.ReadLine();

                if (choix == "1")
                {
                    EcranValiderReservations(gestionnaire);   // Séquence 5
                }
                else if (choix == "2")
                {
                    EcranRemettreEquipement(gestionnaire);    // Précondition de la séquence 4
                }
                else if (choix == "3")
                {
                    EcranRetournerEquipement(gestionnaire);   // Séquence 4
                }
                else if (choix == "0")
                {
                    continuer = false;
                }
                else if (estAdministrateur == true && choix == "4")
                {
                    ((Administrateur)gestionnaire).GererComptes();
                }
                else if (estAdministrateur == true && choix == "5")
                {
                    ((Administrateur)gestionnaire).GererSalles();
                }
                else if (estAdministrateur == true && choix == "6")
                {
                    ((Administrateur)gestionnaire).GererEquipements();
                }
                else if (estAdministrateur == true && choix == "7")
                {
                    ((Administrateur)gestionnaire).ConsulterStatistiques();
                }
                else
                {
                    Console.WriteLine("Choix invalide.");
                }
            }
        }

        // ===================== Méthodes utiles pour lire au clavier =====================

        /// <summary>
        /// Lit un nombre entier. Redemande tant que la saisie n'est pas un nombre.
        /// </summary>
        private int LireEntier(string question)
        {
            int nombre;
            Console.Write(question);
            string saisie = Console.ReadLine();

            while (int.TryParse(saisie, out nombre) == false)
            {
                Console.Write("Veuillez entrer un nombre : ");
                saisie = Console.ReadLine();
            }

            return nombre;
        }

        /// <summary>
        /// Lit une date au format AAAA-MM-JJ. Redemande tant que la date n'est pas valide.
        /// </summary>
        private DateTime LireDate(string question)
        {
            DateTime date;
            Console.Write(question);
            string saisie = Console.ReadLine();

            while (DateTime.TryParseExact(saisie, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date) == false)
            {
                Console.Write("Date invalide, utilisez le format AAAA-MM-JJ : ");
                saisie = Console.ReadLine();
            }

            return date;
        }

        /// <summary>
        /// Pose une question oui/non. Retourne true si l'utilisateur répond "o".
        /// </summary>
        private bool LireOuiNon(string question)
        {
            Console.Write(question);
            string reponse = Console.ReadLine();

            if (reponse != null && reponse.Trim().ToLower() == "o")
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Demande la date, l'heure de début et la durée, et calcule le début et la fin.
        /// Retourne false si les valeurs ne sont pas acceptables.
        /// </summary>
        private bool LirePeriode(out DateTime debut, out DateTime fin)
        {
            DateTime date = LireDate("Date (AAAA-MM-JJ) : ");
            int heureDebut = LireEntier("Heure de début (8 à 20) : ");
            int duree = LireEntier("Durée en heures : ");

            debut = date.AddHours(heureDebut);
            fin = debut.AddHours(duree);

            if (heureDebut < 8 || heureDebut > 20)
            {
                Console.WriteLine("L'heure de début doit être entre 8 et 20.");
                return false;
            }

            if (duree < 1)
            {
                Console.WriteLine("La durée doit être d'au moins 1 heure.");
                return false;
            }

            if (debut < DateTime.Now)
            {
                Console.WriteLine("On ne peut pas réserver dans le passé.");
                return false;
            }

            return true;
        }
    }
}
