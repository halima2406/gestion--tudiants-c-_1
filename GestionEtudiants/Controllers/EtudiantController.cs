using System;
using GestionEtudiants.Services;
using GestionEtudiants.Views;

namespace GestionEtudiants.Controllers
{
    public class EtudiantController
    {
        private EtudiantService service;
        private EtudiantView view;
        
        public EtudiantController(EtudiantService etudiantService)
        {
            service = etudiantService;
            view = new EtudiantView();
        }
      
        public void Ajouter()
        {
            Console.WriteLine("\n--- AJOUTER UN ETUDIANT ---");
            
            string nom = view.DemanderNom();
            string prenom = view.DemanderPrenom();
            
            var etudiant = service.Ajouter(nom, prenom);
            
            view.AfficherSuccesAjout(etudiant);
        }
        
       
        public void Afficher()
        {
            Console.WriteLine("\n--- LISTE DES ETUDIANTS ---");
            
            var etudiants = service.ObtenirTout();
            
            if (etudiants.Count == 0)
            {
                view.AfficherListeVide();
                return;
            }
            
            view.AfficherListe(etudiants);
        }
        
        
        public void AjouterNote()
        {
            Console.WriteLine("\n--- AJOUTER UNE NOTE ---");
            
            if (service.Compter() == 0)
            {
                Console.WriteLine(" Aucun étudiant enregistré ");
                return;
            }
            
       
            var etudiants = service.ObtenirTout();
            view.AfficherListeSimple(etudiants);
            
            int id = view.DemanderIdEtudiant();
            double note = view.DemanderNote();
            
            bool succes = service.AjouterNote(id, note);
            
            if (succes)
            {
                Console.WriteLine("Note ajoutée avec succès ");
            }
            else
            {
                Console.WriteLine(" Étudiant introuvable ");
            }
        }
        
       
        public void AfficherNotesEtudiant()
        {
            Console.WriteLine("\n--- NOTES ET APPRECIATION ---");
            
            if (service.Compter() == 0)
            {
                Console.WriteLine("Aucun étudiant enregistré ");
                return;
            }
            
            var etudiants = service.ObtenirTout();
            view.AfficherListeSimple(etudiants);
            
            int id = view.DemanderIdEtudiant();
            
            var etudiant = service.TrouverParId(id);
            
            if (etudiant == null)
            {
                Console.WriteLine("Étudiant introuvable");
                return;
            }
            
            view.AfficherDetail(etudiant);
        }
    
        public void Supprimer()
        {
            Console.WriteLine("\n--- SUPPRIMER UN ETUDIANT ---");
            
            if (service.Compter() == 0)
            {
                Console.WriteLine(" Aucun étudiant enregistré ");
                return;
            }
            
            var etudiants = service.ObtenirTout();
            view.AfficherListeSimple(etudiants);
            
            int id = view.DemanderIdEtudiant();
            
            bool succes = service.Supprimer(id);
            
            if (succes)
            {
                Console.WriteLine("✓ Étudiant supprimé avec succès !");
            }
            else
            {
                Console.WriteLine("⚠️  Étudiant introuvable !");
            }
        }
        
      
        public void AfficherMeilleur()
        {
            Console.WriteLine("\n--- MEILLEUR ETUDIANT ---");
            
            var meilleur = service.TrouverMeilleur();
            
            if (meilleur == null)
            {
                view.AfficherListeVide();
                return;
            }
            
            view.AfficherMeilleur(meilleur);
        }
        
      
        public void AfficherMoyenneClasse()
        {
            Console.WriteLine("\n--- MOYENNE DE LA CLASSE ---");
            
            if (service.Compter() == 0)
            {
                Console.WriteLine("Aucun étudiant enregistré");
                return;
            }
            
            double moyenne = service.CalculerMoyenneClasse();
            
            view.AfficherMoyenne(moyenne);
        }
    }
}
