using System;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 3 : Annuler une réservation (partie de la réservation).
    /// </summary>
    public partial class Reservation
    {
        /// <summary>
        /// Annule la réservation si elle n'a pas encore commencé.
        /// Séquence 3, étapes 10 à 18.
        /// </summary>
        /// <returns>true si l'annulation est faite, false si elle est refusée</returns>
        public bool Annuler()
        {
            // Étape 11 : on vérifie que la date de début n'est pas déjà passée
            if (DateDebut <= DateTime.Now)
            {
                // Alternative : réservation déjà commencée, on refuse (étape 18)
                return false;
            }

            // On ne peut pas annuler une réservation déjà annulée ou refusée
            if (Statut == StatutReservation.ANNULEE || Statut == StatutReservation.REFUSEE)
            {
                return false;
            }

            // Étape 12 : on change le statut
            Statut = StatutReservation.ANNULEE;

            // Étape 13 : on met à jour la base de données
            BaseDeDonnees.MettreAJour(this);

            // La salle ou l'équipement redevient disponible automatiquement,
            // car VerifierDisponibilite ne tient pas compte des réservations annulées.
            return true;
        }
    }
}
