using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Une réservation faite par un étudiant pour une ressource (salle ou équipement).
    /// La classe est "partial" : Annuler() est dans Sequence3_AnnulerReservation
    /// et Valider() / Refuser() sont dans Sequence5_ValiderReservations.
    /// </summary>
    public partial class Reservation
    {
        public int Id { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public StatutReservation Statut { get; set; }

        // Associations du diagramme de classes
        public Etudiant Etudiant { get; set; }          // l'étudiant qui effectue la réservation (1)
        public Gestionnaire Gestionnaire { get; set; }  // le gestionnaire qui la traite (0..1)
        public Ressource Ressource { get; set; }        // la salle ou l'équipement concerné (1)
        public List<Notification> Notifications { get; set; } // composition (0..*)

        public Reservation(Etudiant etudiant, Ressource ressource, DateTime debut, DateTime fin, StatutReservation statut)
        {
            Etudiant = etudiant;
            Ressource = ressource;
            DateDebut = debut;
            DateFin = fin;
            Statut = statut;
            Gestionnaire = null; // personne ne la traite tant qu'elle est en attente
            Notifications = new List<Notification>();
        }

        /// <summary>
        /// Change la date de début et de fin de la réservation.
        /// </summary>
        public void Modifier(DateTime debut, DateTime fin)
        {
            DateDebut = debut;
            DateFin = fin;
        }

        /// <summary>
        /// Crée une notification et l'envoie.
        /// La notification appartient à la réservation (composition).
        /// Utilisée dans les séquences 2 et 5.
        /// </summary>
        public void CreerNotification(string message)
        {
            Notification notification = new Notification(message);
            Notifications.Add(notification);
            notification.Envoyer();
        }

        public override string ToString()
        {
            return "Réservation n° " + Id
                + " | " + Ressource.Nom
                + " | " + DateDebut.ToString("yyyy-MM-dd HH:mm")
                + " à " + DateFin.ToString("yyyy-MM-dd HH:mm")
                + " | " + Etudiant.Nom
                + " | " + Statut;
        }
    }
}
