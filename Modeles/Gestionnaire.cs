namespace ReservationSalles
{
    /// <summary>
    /// Le gestionnaire valide ou refuse les réservations et s'occupe
    /// de la remise et du retour des équipements.
    /// La classe est "partial" : ses méthodes sont dans les dossiers
    /// Sequence4_RetournerEquipement et Sequence5_ValiderReservations.
    /// </summary>
    public partial class Gestionnaire : Utilisateur
    {
        public Gestionnaire(int id, string nom, string courriel, string motDePasse)
            : base(id, nom, courriel, motDePasse)
        {
        }

        public override string ToString()
        {
            return Nom + " (gestionnaire)";
        }
    }
}
