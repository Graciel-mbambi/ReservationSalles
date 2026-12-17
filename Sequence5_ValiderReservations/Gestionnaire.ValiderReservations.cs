using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 5 : Valider ou refuser des réservations (partie du gestionnaire).
    /// </summary>
    public partial class Gestionnaire
    {
        /// <summary>
        /// Retourne la liste des réservations qui ont le statut EN_ATTENTE.
        /// Séquence 5, étapes 2 à 5.
        /// </summary>
        public List<Reservation> ConsulterReservationsEnAttente()
        {
            // Étape 3 : chercherReservations(statut = EN_ATTENTE)
            List<Reservation> enAttente = BaseDeDonnees.ChercherReservations(StatutReservation.EN_ATTENTE);
            return enAttente;
        }

        /// <summary>
        /// Valide ou refuse une réservation, sauvegarde le changement et notifie l'étudiant.
        /// Séquence 5, étapes 10 à 19.
        /// </summary>
        /// <param name="reservation">La réservation à traiter</param>
        /// <param name="accepter">true pour valider, false pour refuser</param>
        public void ValiderReservation(Reservation reservation, bool accepter)
        {
            string message;

            // Fragment alt : valider ou refuser
            if (accepter == true)
            {
                reservation.Valider();
                message = "Votre réservation n° " + reservation.Id + " (" + reservation.Ressource.Nom + ") est validée.";
            }
            else
            {
                reservation.Refuser();
                message = "Votre réservation n° " + reservation.Id + " (" + reservation.Ressource.Nom + ") est refusée.";
            }

            // Ce gestionnaire devient celui qui a traité la réservation
            reservation.Gestionnaire = this;

            // Étape 15 : mettre à jour la base de données
            BaseDeDonnees.MettreAJour(reservation);

            // Étapes 17 et 18 : créer et envoyer la notification à l'étudiant
            reservation.CreerNotification(message);
        }
    }
}
