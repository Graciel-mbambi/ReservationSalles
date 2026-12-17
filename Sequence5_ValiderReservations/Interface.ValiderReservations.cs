using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 5 : Valider ou refuser des réservations (écran de la console).
    /// </summary>
    public partial class Interface
    {
        /// <summary>
        /// Affiche les réservations en attente. Pour chacune (boucle loop),
        /// le gestionnaire voit les détails et décide de valider ou refuser.
        /// </summary>
        private void EcranValiderReservations(Gestionnaire gestionnaire)
        {
            Console.WriteLine();
            Console.WriteLine("--- Réservations en attente ---");

            // Étapes 1 à 6 : ouvrir et afficher la liste
            List<Reservation> enAttente = gestionnaire.ConsulterReservationsEnAttente();

            if (enAttente.Count == 0)
            {
                Console.WriteLine("Aucune réservation en attente.");
                return;
            }

            Console.WriteLine(enAttente.Count + " réservation(s) à traiter.");

            // Fragment loop : pour chaque réservation en attente
            foreach (Reservation reservation in enAttente)
            {
                // Étapes 7 et 8 : consulter les détails
                Console.WriteLine();
                Console.WriteLine(reservation.ToString());

                // Étape 9 : décider
                string decision = "";
                while (decision != "v" && decision != "r")
                {
                    Console.Write("Valider (v) ou refuser (r) ? ");
                    decision = Console.ReadLine();
                    if (decision != null)
                    {
                        decision = decision.Trim().ToLower();
                    }
                }

                bool accepter = (decision == "v");

                // Étapes 10 à 19
                gestionnaire.ValiderReservation(reservation, accepter);

                // Étape 20
                Console.WriteLine("Statut mis à jour : " + reservation.Statut);
            }
        }
    }
}
