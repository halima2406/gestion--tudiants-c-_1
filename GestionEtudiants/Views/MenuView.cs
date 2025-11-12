using System;

namespace GestionEtudiants.Views
{
    public class MenuView
    {
        public void Afficher()
        {
            Console.WriteLine("   GESTION DES ETUDIANTS");
            Console.WriteLine("1. Ajouter un etudiant");
            Console.WriteLine("2. Afficher les Etudiants");
            Console.WriteLine("3. Ajouter une note à un etudiant");
            Console.WriteLine("4. Afficher les notes un etudiant avec l'appreciation");
            Console.WriteLine("5. Supprimer un Etudiant");
            Console.WriteLine("6. Afficher le Meilleur etudiant");
            Console.WriteLine("7. Afficher la moyenne de la classe");
            Console.WriteLine("8. Quitter");
        }
        
        public string DemanderChoix()
        {
            Console.Write("Que souhaitez-vous faire ? ");
            return Console.ReadLine();
        }
        
        public void AfficherErreur(string message)
        {
            Console.WriteLine(message);
        }
        
        public void AfficherAuRevoir()
        {
            Console.WriteLine("Au revoir !");
        }
        
        
    }
}
