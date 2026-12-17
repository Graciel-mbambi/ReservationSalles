using System;

namespace ReservationSalles
{
    /// <summary>
    /// Un message envoyé à l'étudiant au sujet de sa réservation.
    /// Une notification n'existe pas sans sa réservation (composition).
    /// </summary>
    public class Notification
    {
        // Compteur pour donner un numéro différent à chaque notification
        private static int prochainId = 1;

        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime DateEnvoi { get; set; }

        public Notification(string message)
        {
            Id = prochainId;
            prochainId = prochainId + 1;
            Message = message;
        }

        /// <summary>
        /// Envoie la notification. Ici, on l'affiche simplement dans la console.
        /// </summary>
        public void Envoyer()
        {
            DateEnvoi = DateTime.Now;
            Console.WriteLine("[Notification envoyée à l'étudiant] " + Message);
        }
    }
}
