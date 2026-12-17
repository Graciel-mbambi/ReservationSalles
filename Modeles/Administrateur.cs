using System;

namespace ReservationSalles
{
    /// <summary>
    /// L'administrateur est un gestionnaire spécialisé (héritage).
    /// Il peut tout faire comme le gestionnaire, et il gère en plus
    /// les comptes, les salles, les équipements et les statistiques.
    /// </summary>
    public class Administrateur : Gestionnaire
    {
        public Administrateur(int id, string nom, string courriel, string motDePasse)
            : base(id, nom, courriel, motDePasse)
        {
        }

        /// <summary>
        /// Affiche la liste de tous les comptes.
        /// </summary>
        public void GererComptes()
        {
            Console.WriteLine("--- Comptes ---");
            foreach (Utilisateur utilisateur in BaseDeDonnees.Utilisateurs)
            {
                Console.WriteLine(utilisateur.Id + " - " + utilisateur.Nom + " - " + utilisateur.Courriel);
            }
        }

        /// <summary>
        /// Affiche la liste de toutes les salles.
        /// </summary>
        public void GererSalles()
        {
            Console.WriteLine("--- Salles ---");
            foreach (Salle salle in BaseDeDonnees.Salles)
            {
                Console.WriteLine(salle.ToString());
            }
        }

        /// <summary>
        /// Affiche la liste de tous les équipements avec leur état.
        /// </summary>
        public void GererEquipements()
        {
            Console.WriteLine("--- Équipements ---");
            foreach (Equipement equipement in BaseDeDonnees.Equipements)
            {
                Console.WriteLine(equipement.ToString());
            }
        }

        /// <summary>
        /// Compte les réservations selon leur statut et les affiche.
        /// </summary>
        public void ConsulterStatistiques()
        {
            int enAttente = 0;
            int validees = 0;
            int refusees = 0;
            int annulees = 0;

            foreach (Reservation reservation in BaseDeDonnees.Reservations)
            {
                if (reservation.Statut == StatutReservation.EN_ATTENTE)
                {
                    enAttente = enAttente + 1;
                }
                else if (reservation.Statut == StatutReservation.VALIDEE)
                {
                    validees = validees + 1;
                }
                else if (reservation.Statut == StatutReservation.REFUSEE)
                {
                    refusees = refusees + 1;
                }
                else if (reservation.Statut == StatutReservation.ANNULEE)
                {
                    annulees = annulees + 1;
                }
            }

            Console.WriteLine("--- Statistiques d'utilisation ---");
            Console.WriteLine("Nombre total de réservations : " + BaseDeDonnees.Reservations.Count);
            Console.WriteLine("En attente : " + enAttente);
            Console.WriteLine("Validées : " + validees);
            Console.WriteLine("Refusées : " + refusees);
            Console.WriteLine("Annulées : " + annulees);
        }

        public override string ToString()
        {
            return Nom + " (administrateur)";
        }
    }
}
