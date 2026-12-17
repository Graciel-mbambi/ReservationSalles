namespace ReservationSalles
{
    /// <summary>
    /// Un équipement informatique (portable, projecteur, etc.) qu'un étudiant peut réserver.
    /// </summary>
    public class Equipement : Ressource
    {
        public string Type { get; set; }
        public string NumeroSerie { get; set; }
        public EtatEquipement Etat { get; set; }

        public Equipement(int id, string nom, string type, string numeroSerie)
            : base(id, nom)
        {
            Type = type;
            NumeroSerie = numeroSerie;
            Etat = EtatEquipement.DISPONIBLE;
        }

        /// <summary>
        /// Change l'état de l'équipement (DISPONIBLE, REMIS ou EN_REPARATION).
        /// Utilisée par le gestionnaire dans la séquence 4.
        /// </summary>
        public void ChangerEtat(EtatEquipement etat)
        {
            Etat = etat;
        }

        public override string ToString()
        {
            return Nom + " - " + Type + " - n° " + NumeroSerie + " - " + Etat;
        }
    }
}
