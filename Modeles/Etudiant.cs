using System;

namespace ReservationSalles
{
    /// <summary>
    /// Un étudiant peut réserver des salles et des équipements, et annuler ses réservations.
    /// La classe est "partial" : les méthodes de chaque scénario sont dans le dossier
    /// de leur diagramme de séquence (Sequence1, Sequence2, Sequence3).
    /// </summary>
    public partial class Etudiant : Utilisateur
    {
        public string Matricule { get; set; }

        public Etudiant(int id, string nom, string courriel, string motDePasse, string matricule)
            : base(id, nom, courriel, motDePasse)
        {
            Matricule = matricule;
        }

        /// <summary>
        /// Change les dates d'une réservation (méthode du diagramme de classes).
        /// </summary>
        public void ModifierReservation(Reservation reservation, DateTime debut, DateTime fin)
        {
            reservation.Modifier(debut, fin);
            BaseDeDonnees.MettreAJour(reservation);
        }

        public override string ToString()
        {
            return Nom + " (" + Matricule + ")";
        }
    }
}
