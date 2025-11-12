using System;
using GestionEtudiants.Services;
using GestionEtudiants.Controllers;
using GestionEtudiants.Views;

namespace GestionEtudiants
{
    class Program
    {
        static void Main()
        {
            
            EtudiantService etudiantService = new EtudiantService();
            
            EtudiantController etudiantController = new EtudiantController(etudiantService);
            
            MenuView menuView = new MenuView();
            
            
           
            
            while (true)
            {
                menuView.Afficher();
                string choix = menuView.DemanderChoix();
                Console.WriteLine();
                
                switch (choix)
                {
                    case "1":
                        etudiantController.Ajouter();
                        break;
                    case "2":
                        etudiantController.Afficher();
                        break;
                    case "3":
                        etudiantController.AjouterNote();
                        break;
                    case "4":
                        etudiantController.AfficherNotesEtudiant();
                        break;
                    case "5":
                        etudiantController.Supprimer();
                        break;
                    case "6":
                        etudiantController.AfficherMeilleur();
                        break;
                    case "7":
                        etudiantController.AfficherMoyenneClasse();
                        break;
                    case "8":
                       // continuer = false;
                        menuView.AfficherAuRevoir();
                        break;
                    default:
                        menuView.AfficherErreur("Option invalide !");
                        break;
                }
                
                
            }
        }
    }
}
