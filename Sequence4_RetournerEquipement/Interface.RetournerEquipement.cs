using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 4 : Retourner un équipement (écrans de la console).
    /// </summary>
    public partial class Interface
    {
        /// <summary>
        /// Le gestionnaire remet un équipement à l'étudiant qui l'a réservé.
        /// On affiche seulement les réservations d'équipement validées dont l'équipement est au comptoir.
        /// </summary>
        private void EcranRemettreEquipement(Gestionnaire gestionnaire)
        {
            Console.WriteLine();
            Console.WriteLine("--- Remettre un équipement ---");

            List<Reservation> aRemettre = new List<Reservation>();
            foreach (Reservation reservation in BaseDeDonnees.ChercherReservations(StatutReservation.VALIDEE))
            {
                if (reservation.Ressource is Equipement)
                {
                    Equipement equipement = (Equipement)reservation.Ressource;
                    if (equipement.Etat == EtatEquipement.DISPONIBLE)
                    {
                        aRemettre.Add(reservation);
                    }
                }
            }

            if (aRemettre.Count == 0)
            {
                Console.WriteLine("Aucun équipement à remettre (la réservation doit être validée).");
                return;
            }

            for (int i = 0; i < aRemettre.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + aRemettre[i].ToString());
            }

            int numero = LireEntier("Numéro de la réservation : ");
            if (numero < 1 || numero > aRemettre.Count)
            {
                Console.WriteLine("Cette réservation n'existe pas.");
                return;
            }

            gestionnaire.EnregistrerRemise(aRemettre[numero - 1]);
            Console.WriteLine("Équipement remis à l'étudiant.");
        }

        /// <summary>
        /// L'étudiant rapporte un équipement. Le gestionnaire cherche la réservation,
        /// vérifie l'état de l'équipement et enregistre le retour.
        /// </summary>
        private void EcranRetournerEquipement(Gestionnaire gestionnaire)
        {
            Console.WriteLine();
            Console.WriteLine("--- Retourner un équipement ---");

            // Étape 1 : l'étudiant rapporte l'équipement, le gestionnaire le choisit
            for (int i = 0; i < BaseDeDonnees.Equipements.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + BaseDeDonnees.Equipements[i].ToString());
            }

            int numero = LireEntier("Numéro de l'équipement rapporté : ");
            if (numero < 1 || numero > BaseDeDonnees.Equipements.Count)
            {
                Console.WriteLine("Cet équipement n'existe pas.");
                return;
            }
            Equipement equipement = BaseDeDonnees.Equipements[numero - 1];

            // Étapes 2 à 4 : rechercher la réservation
            Reservation reservation = gestionnaire.RechercherReservation(equipement);

            if (reservation == null)
            {
                // Alternative : aucune réservation trouvée (étapes 19 à 22)
                Console.WriteLine("Réservation introuvable pour cet équipement.");
                Console.WriteLine("Vérifiez auprès de l'étudiant puis recommencez la recherche.");
                return;
            }

            // Étapes 6 et 7 : afficher la réservation
            Console.WriteLine("Réservation trouvée : " + reservation.ToString());

            // Étape 8 : le gestionnaire vérifie l'état de l'équipement
            bool estAbime = LireOuiNon("L'équipement est-il abîmé ? (o/n) : ");

            // Étapes 9 à 11 : enregistrer le retour
            gestionnaire.EnregistrerRetour(reservation);

            // Fragment opt : équipement abîmé (étapes 12 à 14)
            if (estAbime == true)
            {
                gestionnaire.SignalerEquipementEndommage(equipement);
            }

            // Étapes 17 et 18
            Console.WriteLine("Retour enregistré. État de l'équipement : " + equipement.Etat);
        }
    }
}
