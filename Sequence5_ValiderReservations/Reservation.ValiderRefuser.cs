namespace ReservationSalles
{
    /// <summary>
    /// Séquence 5 : Valider ou refuser des réservations (partie de la réservation).
    /// </summary>
    public partial class Reservation
    {
        /// <summary>
        /// Le gestionnaire accepte la réservation (étapes 11 et 12).
        /// </summary>
        public void Valider()
        {
            Statut = StatutReservation.VALIDEE;
        }

        /// <summary>
        /// Le gestionnaire refuse la réservation (étapes 13 et 14).
        /// </summary>
        public void Refuser()
        {
            Statut = StatutReservation.REFUSEE;
        }
    }
}
