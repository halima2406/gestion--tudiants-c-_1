namespace GestionEtudiants.Entities
{
    public class Etudiant
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public double Note { get; set; }
        
        
        public string ObtenirAppreciation()
        {
            if (Note >= 16)
                return "Très Bien";
            else if (Note >= 14)
                return "Bien";
            else if (Note >= 12)
                return "Assez Bien";
            else if (Note >= 10)
                return "Passable";
            else
                return "Insuffisant";
        }
    }
}
