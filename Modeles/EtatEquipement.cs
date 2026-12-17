namespace ReservationSalles
{
    /// <summary>
    /// Les états possibles d'un équipement (énumération du diagramme de classes).
    /// DISPONIBLE : l'équipement est au comptoir.
    /// REMIS : l'équipement a été donné à un étudiant.
    /// EN_REPARATION : l'équipement est abîmé.
    /// </summary>
    public enum EtatEquipement
    {
        DISPONIBLE,
        REMIS,
        EN_REPARATION
    }
}
