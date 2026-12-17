using System;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 2 : Réserver un équipement (partie de l'étudiant).
    /// </summary>
    public partial class Etudiant
    {
        /// <summary>
        /// Crée une réservation d'équipement avec le statut EN_ATTENTE et l'enregistre.
        /// Séquence 2, étapes 10 à 13.
        /// </summary>
        /// <param name="equipement">L'équipement choisi</param>
        /// <param name="debut">Date et heure de début</param>
        /// <param name="fin">Date et heure de fin</param>
        /// <returns>La réservation créée</returns>
        public Reservation ReserverEquipement(Equipement equipement, DateTime debut, DateTime fin)
        {
            // Étape 11 : on crée la réservation en attente
            Reservation reservation = new Reservation(this, equipement, debut, fin, StatutReservation.EN_ATTENTE);

            // Étape 12 : on l'enregistre dans la base de données
            BaseDeDonnees.Enregistrer(reservation);

            return reservation;
        }
    }
}
