using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Classe abstraite pour tout ce qui peut être réservé.
    /// Salle et Equipement héritent de cette classe.
    /// </summary>
    public abstract class Ressource
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        public Ressource(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }

        /// <summary>
        /// Vérifie si la ressource est libre entre debut et fin.
        /// On demande à la base de données les réservations qui touchent cette période
        /// (séquence 1 étapes 9 à 12, séquence 2 étapes 3 à 6).
        /// </summary>
        /// <returns>true si aucune réservation active ne chevauche la période</returns>
        public bool VerifierDisponibilite(DateTime debut, DateTime fin)
        {
            List<Reservation> reservationsExistantes = BaseDeDonnees.ChercherReservations(this, debut, fin);

            if (reservationsExistantes.Count == 0)
            {
                return true;
            }

            return false;
        }
    }
}
