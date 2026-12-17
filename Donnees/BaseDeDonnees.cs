using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Simule la base de données avec des listes en mémoire.
    /// Les données sont perdues quand on ferme le programme.
    /// Les noms des méthodes sont les mêmes que dans les diagrammes de séquence
    /// (chercherCompte, chercherReservations, enregistrer, mettreAJour...).
    /// </summary>
    public static class BaseDeDonnees
    {
        public static List<Utilisateur> Utilisateurs = new List<Utilisateur>();
        public static List<Salle> Salles = new List<Salle>();
        public static List<Equipement> Equipements = new List<Equipement>();
        public static List<Reservation> Reservations = new List<Reservation>();

        // Numéro donné à la prochaine réservation enregistrée
        private static int prochainIdReservation = 1;

        /// <summary>
        /// Le constructeur statique remplit la base avec des données de test.
        /// </summary>
        static BaseDeDonnees()
        {
            // Comptes de test
            Etudiant etudiant1 = new Etudiant(1, "Graciel Mbambi", "graciel@college.ca", "1234", "E1001");
            Etudiant etudiant2 = new Etudiant(2, "Nada Younes", "nada@college.ca", "1234", "E1002");
            Gestionnaire gestionnaire = new Gestionnaire(3, "Arame Diop", "gestion@college.ca", "1234");
            Administrateur administrateur = new Administrateur(4, "Sarah Ramdane Cherif", "admin@college.ca", "1234");

            Utilisateurs.Add(etudiant1);
            Utilisateurs.Add(etudiant2);
            Utilisateurs.Add(gestionnaire);
            Utilisateurs.Add(administrateur);

            // Salles
            Salles.Add(new Salle(1, "Salle A-101", 4, "Bibliothèque, 1er étage"));
            Salles.Add(new Salle(2, "Salle A-102", 6, "Bibliothèque, 1er étage"));
            Salles.Add(new Salle(3, "Salle B-201", 10, "Pavillon B, 2e étage"));

            // Équipements
            Equipement portable1 = new Equipement(4, "Portable Dell 1", "Portable", "PC-001");
            Equipement portable2 = new Equipement(5, "Portable Dell 2", "Portable", "PC-002");
            Equipement projecteur = new Equipement(6, "Projecteur Epson", "Projecteur", "PJ-001");
            Equipements.Add(portable1);
            Equipements.Add(portable2);
            Equipements.Add(projecteur);

            // Réservations de départ pour pouvoir tester tout de suite
            DateTime demain = DateTime.Today.AddDays(1);

            // 1) Une réservation de salle en attente (pour tester la validation)
            Enregistrer(new Reservation(etudiant2, Salles[0], demain.AddHours(10), demain.AddHours(12), StatutReservation.EN_ATTENTE));

            // 2) Une réservation de salle validée dans le futur (pour tester l'annulation)
            Enregistrer(new Reservation(etudiant1, Salles[2], demain.AddHours(14), demain.AddHours(16), StatutReservation.VALIDEE));

            // 3) Un portable déjà remis à un étudiant (pour tester le retour)
            Enregistrer(new Reservation(etudiant1, portable1, DateTime.Today.AddHours(8), demain.AddHours(8), StatutReservation.VALIDEE));
            portable1.ChangerEtat(EtatEquipement.REMIS);
        }

        /// <summary>
        /// Cherche un compte avec son courriel (séquence 1, étape 3).
        /// </summary>
        /// <returns>Le compte trouvé, ou null s'il n'existe pas</returns>
        public static Utilisateur ChercherCompte(string courriel)
        {
            foreach (Utilisateur utilisateur in Utilisateurs)
            {
                if (utilisateur.Courriel == courriel)
                {
                    return utilisateur;
                }
            }
            return null;
        }

        /// <summary>
        /// Cherche les réservations actives (en attente ou validées) d'une ressource
        /// qui chevauchent la période demandée (séquences 1 et 2).
        /// Les réservations annulées ou refusées ne bloquent pas la ressource.
        /// </summary>
        public static List<Reservation> ChercherReservations(Ressource ressource, DateTime debut, DateTime fin)
        {
            List<Reservation> resultat = new List<Reservation>();

            foreach (Reservation reservation in Reservations)
            {
                bool estActive = reservation.Statut == StatutReservation.EN_ATTENTE || reservation.Statut == StatutReservation.VALIDEE;

                // Deux périodes se chevauchent si l'une commence avant la fin de l'autre
                bool chevauche = reservation.DateDebut < fin && debut < reservation.DateFin;

                if (reservation.Ressource == ressource && estActive && chevauche)
                {
                    resultat.Add(reservation);
                }
            }

            return resultat;
        }

        /// <summary>
        /// Cherche toutes les réservations d'un étudiant (séquence 3, étape 3).
        /// </summary>
        public static List<Reservation> ChercherReservations(Etudiant etudiant)
        {
            List<Reservation> resultat = new List<Reservation>();

            foreach (Reservation reservation in Reservations)
            {
                if (reservation.Etudiant == etudiant)
                {
                    resultat.Add(reservation);
                }
            }

            return resultat;
        }

        /// <summary>
        /// Cherche toutes les réservations qui ont un statut donné (séquence 5, étape 3).
        /// </summary>
        public static List<Reservation> ChercherReservations(StatutReservation statut)
        {
            List<Reservation> resultat = new List<Reservation>();

            foreach (Reservation reservation in Reservations)
            {
                if (reservation.Statut == statut)
                {
                    resultat.Add(reservation);
                }
            }

            return resultat;
        }

        /// <summary>
        /// Cherche la réservation validée d'un équipement qui est présentement remis
        /// à un étudiant (séquence 4, étape 4).
        /// </summary>
        /// <returns>La réservation trouvée, ou null si aucune</returns>
        public static Reservation ChercherReservation(Equipement equipement)
        {
            if (equipement.Etat != EtatEquipement.REMIS)
            {
                return null;
            }

            foreach (Reservation reservation in Reservations)
            {
                if (reservation.Ressource == equipement && reservation.Statut == StatutReservation.VALIDEE)
                {
                    return reservation;
                }
            }

            return null;
        }

        /// <summary>
        /// Ajoute une nouvelle réservation et lui donne un numéro (séquences 1 et 2).
        /// </summary>
        public static void Enregistrer(Reservation reservation)
        {
            reservation.Id = prochainIdReservation;
            prochainIdReservation = prochainIdReservation + 1;
            Reservations.Add(reservation);
        }

        /// <summary>
        /// Sauvegarde les changements d'une réservation (séquences 3, 4 et 5).
        /// Comme les données sont en mémoire, l'objet est déjà modifié dans la liste.
        /// Avec une vraie base de données, on ferait un UPDATE ici.
        /// </summary>
        public static bool MettreAJour(Reservation reservation)
        {
            return Reservations.Contains(reservation);
        }
    }
}
