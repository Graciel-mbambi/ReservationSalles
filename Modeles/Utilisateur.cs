using System;
using System.Collections.Generic;

namespace ReservationSalles
{
    /// <summary>
    /// Classe abstraite qui représente un utilisateur du système.
    /// Etudiant et Gestionnaire héritent de cette classe.
    /// </summary>
    public abstract class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Courriel { get; set; }
        public string MotDePasse { get; set; }

        public Utilisateur(int id, string nom, string courriel, string motDePasse)
        {
            Id = id;
            Nom = nom;
            Courriel = courriel;
            MotDePasse = motDePasse;
        }

        /// <summary>
        /// Vérifie le courriel et le mot de passe de l'utilisateur.
        /// Séquence 1, étapes 2 à 4 : authentifier puis chercherCompte dans la base de données.
        /// </summary>
        /// <param name="courriel">Courriel saisi</param>
        /// <param name="motDePasse">Mot de passe saisi</param>
        /// <returns>true si les identifiants sont corrects, sinon false</returns>
        public bool Authentifier(string courriel, string motDePasse)
        {
            // On cherche le compte qui a ce courriel dans la base de données
            Utilisateur compte = BaseDeDonnees.ChercherCompte(courriel);

            // Aucun compte avec ce courriel
            if (compte == null)
            {
                return false;
            }

            // Le compte trouvé n'est pas cet utilisateur
            if (compte != this)
            {
                return false;
            }

            // Le mot de passe ne correspond pas
            if (compte.MotDePasse != motDePasse)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Retourne la liste des salles libres pour une période.
        /// Pour chaque salle, on appelle VerifierDisponibilite (séquence 1, étapes 8 à 12).
        /// </summary>
        public List<Salle> ConsulterDisponibiliteSalles(DateTime debut, DateTime fin)
        {
            List<Salle> sallesDisponibles = new List<Salle>();

            foreach (Salle salle in BaseDeDonnees.Salles)
            {
                if (salle.VerifierDisponibilite(debut, fin) == true)
                {
                    sallesDisponibles.Add(salle);
                }
            }

            return sallesDisponibles;
        }

        /// <summary>
        /// Retourne la liste des équipements libres pour une période.
        /// Un équipement en réparation n'est jamais disponible (séquence 2, étapes 2 à 6).
        /// </summary>
        public List<Equipement> ConsulterDisponibiliteEquipements(DateTime debut, DateTime fin)
        {
            List<Equipement> equipementsDisponibles = new List<Equipement>();

            foreach (Equipement equipement in BaseDeDonnees.Equipements)
            {
                if (equipement.Etat != EtatEquipement.EN_REPARATION && equipement.VerifierDisponibilite(debut, fin) == true)
                {
                    equipementsDisponibles.Add(equipement);
                }
            }

            return equipementsDisponibles;
        }
    }
}
