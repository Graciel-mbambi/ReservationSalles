namespace ReservationSalles
{
    /// <summary>
    /// Séquence 4 : Retourner un équipement (partie du gestionnaire).
    /// Contient aussi la remise de l'équipement, qui est la précondition de la séquence 4.
    /// </summary>
    public partial class Gestionnaire
    {
        /// <summary>
        /// Remet un équipement réservé à l'étudiant : l'équipement passe à l'état REMIS.
        /// </summary>
        public void EnregistrerRemise(Reservation reservation)
        {
            Equipement equipement = (Equipement)reservation.Ressource;
            equipement.ChangerEtat(EtatEquipement.REMIS);
            BaseDeDonnees.MettreAJour(reservation);
        }

        /// <summary>
        /// Cherche la réservation d'un équipement qui a été remis à un étudiant.
        /// Séquence 4, étapes 3 à 5 (ou 19 si aucune réservation).
        /// </summary>
        /// <returns>La réservation trouvée, ou null</returns>
        public Reservation RechercherReservation(Equipement equipement)
        {
            // Étape 4 : on cherche dans la base de données
            Reservation reservation = BaseDeDonnees.ChercherReservation(equipement);
            return reservation;
        }

        /// <summary>
        /// Enregistre le retour : l'équipement redevient DISPONIBLE.
        /// Séquence 4, étapes 10, 11, 15 et 16.
        /// </summary>
        public void EnregistrerRetour(Reservation reservation)
        {
            Equipement equipement = (Equipement)reservation.Ressource;

            // Étape 11 : l'équipement est de nouveau disponible
            equipement.ChangerEtat(EtatEquipement.DISPONIBLE);

            // Étape 15 : on enregistre le retour
            BaseDeDonnees.MettreAJour(reservation);
        }

        /// <summary>
        /// Signale qu'un équipement est abîmé : il passe à l'état EN_REPARATION.
        /// Séquence 4, fragment opt, étapes 13 et 14.
        /// </summary>
        public void SignalerEquipementEndommage(Equipement equipement)
        {
            equipement.ChangerEtat(EtatEquipement.EN_REPARATION);
        }
    }
}
