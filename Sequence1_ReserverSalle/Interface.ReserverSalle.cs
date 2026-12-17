using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 1 : Réserver une salle (écran de la console).
    /// </summary>
    public partial class Interface
    {
        /// <summary>
        /// L'étudiant choisit une salle, une date et une plage horaire.
        /// Si la salle est libre, il confirme et la réservation est créée "en attente".
        /// Sinon, on lui propose d'autres plages horaires.
        /// </summary>
        private void EcranReserverSalle(Etudiant etudiant)
        {
            Console.WriteLine();
            Console.WriteLine("--- Réserver une salle ---");

            // Étape 7 : l'étudiant choisit la salle
            for (int i = 0; i < BaseDeDonnees.Salles.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + BaseDeDonnees.Salles[i].ToString());
            }

            int numero = LireEntier("Numéro de la salle : ");
            if (numero < 1 || numero > BaseDeDonnees.Salles.Count)
            {
                Console.WriteLine("Cette salle n'existe pas.");
                return;
            }
            Salle salle = BaseDeDonnees.Salles[numero - 1];

            // Étape 7 (suite) : la date et la plage horaire
            DateTime debut;
            DateTime fin;
            if (LirePeriode(out debut, out fin) == false)
            {
                return;
            }

            // Étapes 8 à 12 : on consulte les salles disponibles pour cette période
            List<Salle> sallesDisponibles = etudiant.ConsulterDisponibiliteSalles(debut, fin);

            if (sallesDisponibles.Contains(salle))
            {
                // Alternative : salle disponible (étapes 13 à 21)
                Console.WriteLine("La salle " + salle.Nom + " est disponible.");

                if (LireOuiNon("Confirmer la réservation ? (o/n) : ") == true)
                {
                    Reservation reservation = etudiant.ReserverSalle(salle, debut, fin);
                    Console.WriteLine("Réservation en attente. Numéro : " + reservation.Id);
                }
                else
                {
                    Console.WriteLine("Réservation abandonnée.");
                }
            }
            else
            {
                // Alternative : salle non disponible (étapes 22 et 23)
                Console.WriteLine("Aucune disponibilité pour cette plage horaire.");
                ProposerAutresPlages(salle, debut, fin);
            }
        }

        /// <summary>
        /// Affiche les autres plages horaires libres pour la même salle, le même jour,
        /// avec la même durée (étape 23 : proposer d'autres plages horaires).
        /// </summary>
        private void ProposerAutresPlages(Salle salle, DateTime debut, DateTime fin)
        {
            DateTime jour = debut.Date;
            int duree = (int)(fin - debut).TotalHours;
            bool auMoinsUne = false;

            Console.WriteLine("Autres plages libres pour " + salle.Nom + " le " + jour.ToString("yyyy-MM-dd") + " :");

            for (int heure = 8; heure + duree <= 21; heure++)
            {
                DateTime autreDebut = jour.AddHours(heure);
                DateTime autreFin = autreDebut.AddHours(duree);

                if (autreDebut > DateTime.Now && salle.VerifierDisponibilite(autreDebut, autreFin) == true)
                {
                    Console.WriteLine("  - de " + autreDebut.ToString("HH:mm") + " à " + autreFin.ToString("HH:mm"));
                    auMoinsUne = true;
                }
            }

            if (auMoinsUne == false)
            {
                Console.WriteLine("  Aucune autre plage libre ce jour-là.");
            }
        }
    }
}
