using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Séquence 2 : Réserver un équipement (écran de la console).
    /// </summary>
    public partial class Interface
    {
        /// <summary>
        /// L'étudiant choisit un type d'équipement, une date et une durée.
        /// Si un équipement de ce type est libre, il confirme et la réservation est créée.
        /// Il peut recevoir une confirmation (étape optionnelle).
        /// Sinon, le système refuse et propose une autre date.
        /// </summary>
        private void EcranReserverEquipement(Etudiant etudiant)
        {
            Console.WriteLine();
            Console.WriteLine("--- Réserver un équipement ---");

            // Étape 1 : choisir le type d'équipement
            List<string> types = new List<string>();
            foreach (Equipement equipement in BaseDeDonnees.Equipements)
            {
                if (types.Contains(equipement.Type) == false)
                {
                    types.Add(equipement.Type);
                }
            }

            for (int i = 0; i < types.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + types[i]);
            }

            int numero = LireEntier("Numéro du type : ");
            if (numero < 1 || numero > types.Count)
            {
                Console.WriteLine("Ce type n'existe pas.");
                return;
            }
            string typeChoisi = types[numero - 1];

            // Étape 1 (suite) : la date et la durée
            DateTime debut;
            DateTime fin;
            if (LirePeriode(out debut, out fin) == false)
            {
                return;
            }

            // Étapes 2 à 6 : on vérifie la disponibilité
            Equipement equipementLibre = TrouverEquipementLibre(etudiant, typeChoisi, debut, fin);

            if (equipementLibre != null)
            {
                // Alternative : équipement disponible (étapes 7 à 18)
                Console.WriteLine("Disponible : " + equipementLibre.Nom + " (n° " + equipementLibre.NumeroSerie + ")");

                if (LireOuiNon("Confirmer la réservation ? (o/n) : ") == false)
                {
                    Console.WriteLine("Réservation abandonnée.");
                    return;
                }

                Reservation reservation = etudiant.ReserverEquipement(equipementLibre, debut, fin);

                // Fragment opt : envoi d'une confirmation (étapes 14 à 16)
                if (LireOuiNon("Voulez-vous recevoir une confirmation ? (o/n) : ") == true)
                {
                    reservation.CreerNotification("Votre réservation n° " + reservation.Id + " (" + equipementLibre.Nom + ") est enregistrée.");
                }

                Console.WriteLine("Réservation enregistrée. Numéro : " + reservation.Id);
            }
            else
            {
                // Alternative : équipement non disponible (étapes 19 et 20)
                Console.WriteLine("Aucun équipement de type " + typeChoisi + " n'est disponible.");
                ProposerAutreDate(etudiant, typeChoisi, debut, fin);
            }
        }

        /// <summary>
        /// Retourne le premier équipement libre du type demandé, ou null s'il n'y en a pas.
        /// </summary>
        private Equipement TrouverEquipementLibre(Etudiant etudiant, string type, DateTime debut, DateTime fin)
        {
            List<Equipement> equipementsDisponibles = etudiant.ConsulterDisponibiliteEquipements(debut, fin);

            foreach (Equipement equipement in equipementsDisponibles)
            {
                if (equipement.Type == type)
                {
                    return equipement;
                }
            }

            return null;
        }

        /// <summary>
        /// Cherche, dans les 7 jours suivants, une date où un équipement du même type
        /// est libre à la même heure (étape 20 : proposer une autre date).
        /// </summary>
        private void ProposerAutreDate(Etudiant etudiant, string type, DateTime debut, DateTime fin)
        {
            for (int jour = 1; jour <= 7; jour++)
            {
                DateTime autreDebut = debut.AddDays(jour);
                DateTime autreFin = fin.AddDays(jour);

                if (TrouverEquipementLibre(etudiant, type, autreDebut, autreFin) != null)
                {
                    Console.WriteLine("Autre date proposée : le " + autreDebut.ToString("yyyy-MM-dd") + " de " + autreDebut.ToString("HH:mm") + " à " + autreFin.ToString("HH:mm"));
                    return;
                }
            }

            Console.WriteLine("Aucune autre date libre dans les 7 prochains jours.");
        }
    }
}
