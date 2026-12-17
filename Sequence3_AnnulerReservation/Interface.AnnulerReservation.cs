using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 3 : Annuler une réservation (écran de la console).
    /// </summary>
    public partial class Interface
    {
        /// <summary>
        /// Affiche l'historique de l'étudiant. Il choisit une réservation à annuler.
        /// L'annulation est refusée si la réservation a déjà commencé.
        /// </summary>
        private void EcranAnnulerReservation(Etudiant etudiant)
        {
            Console.WriteLine();
            Console.WriteLine("--- Annuler une réservation ---");

            // Étapes 1 à 6 : ouvrir et afficher l'historique
            List<Reservation> historique = etudiant.ConsulterHistorique();

            if (historique.Count == 0)
            {
                Console.WriteLine("Vous n'avez aucune réservation.");
                return;
            }

            for (int i = 0; i < historique.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + historique[i].ToString());
            }

            // Étape 7 : choisir la réservation
            int numero = LireEntier("Numéro de la réservation à annuler : ");
            if (numero < 1 || numero > historique.Count)
            {
                Console.WriteLine("Cette réservation n'existe pas.");
                return;
            }
            Reservation reservation = historique[numero - 1];

            // Étape 8 : demander l'annulation
            if (LireOuiNon("Voulez-vous vraiment annuler cette réservation ? (o/n) : ") == false)
            {
                Console.WriteLine("Rien n'a été annulé.");
                return;
            }

            // Étapes 9 à 20
            bool annulee = etudiant.AnnulerReservation(reservation);

            if (annulee == true)
            {
                // Alternative : annulation permise
                Console.WriteLine("Réservation annulée.");
            }
            else
            {
                // Alternative : annulation refusée
                Console.WriteLine("Annulation refusée : la réservation a déjà commencé ou n'est plus active.");
            }
        }
    }
}
