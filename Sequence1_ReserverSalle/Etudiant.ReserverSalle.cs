using System;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 1 : Réserver une salle (partie de l'étudiant).
    /// </summary>
    public partial class Etudiant
    {
        /// <summary>
        /// Crée une réservation de salle avec le statut EN_ATTENTE et l'enregistre.
        /// Séquence 1, étapes 16 à 20.
        /// </summary>
        /// <param name="salle">La salle choisie</param>
        /// <param name="debut">Date et heure de début</param>
        /// <param name="fin">Date et heure de fin</param>
        /// <returns>La réservation créée</returns>
        public Reservation ReserverSalle(Salle salle, DateTime debut, DateTime fin)
        {
            // Étape 17 : on crée la réservation. Elle attend la validation du gestionnaire.
            Reservation reservation = new Reservation(this, salle, debut, fin, StatutReservation.EN_ATTENTE);

            // Étape 18 : on l'enregistre dans la base de données
            BaseDeDonnees.Enregistrer(reservation);

            // Étape 20 : on retourne la réservation à l'interface
            return reservation;
        }
    }
}
