namespace ReservationSalles
{
    /// <summary>
    /// Une salle d'étude qu'un étudiant peut réserver.
    /// </summary>
    public class Salle : Ressource
    {
        public int Capacite { get; set; }
        public string Emplacement { get; set; }

        public Salle(int id, string nom, int capacite, string emplacement)
            : base(id, nom)
        {
            Capacite = capacite;
            Emplacement = emplacement;
        }

        public override string ToString()
        {
            return Nom + " - " + Capacite + " places - " + Emplacement;
        }
    }
}
