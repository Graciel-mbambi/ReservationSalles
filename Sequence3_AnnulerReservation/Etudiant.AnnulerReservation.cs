using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 3 : Annuler une réservation (partie de l'étudiant).
    /// </summary>
    public partial class Etudiant
    {
        /// <summary>
        /// Retourne toutes les réservations de l'étudiant.
        /// Séquence 3, étapes 2 à 5.
        /// </summary>
        public List<Reservation> ConsulterHistorique()
        {
            // Étape 3 : on cherche les réservations de cet étudiant dans la base de données
            List<Reservation> historique = BaseDeDonnees.ChercherReservations(this);
            return historique;
        }

        /// <summary>
        /// Demande à la réservation de s'annuler.
        /// Séquence 3, étapes 9 et 10.
        /// </summary>
        /// <returns>true si l'annulation est faite, sinon false</returns>
        public bool AnnulerReservation(Reservation reservation)
        {
            bool resultat = reservation.Annuler();
            return resultat;
        }
    }
}
