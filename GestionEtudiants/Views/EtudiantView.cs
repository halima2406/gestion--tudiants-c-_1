using System;
using System.Collections.Generic;
using GestionEtudiants.Entities;

namespace GestionEtudiants.Views
{
    public class EtudiantView
    {
        public string DemanderNom()
        {
            Console.Write("Nom de l'étudiant : ");
            return Console.ReadLine();
        }
        
        public string DemanderPrenom()
        {
            Console.Write("Prénom de l'étudiant : ");
            return Console.ReadLine();
        }
        
        public int DemanderIdEtudiant()
        {
            Console.Write("ID de l'étudiant : ");
            return int.Parse(Console.ReadLine());
        }
        
        public double DemanderNote()
        {
            Console.Write("Note (sur 20) : ");
            return double.Parse(Console.ReadLine());
        }
        
        public void AfficherSuccesAjout(Etudiant etudiant)
        {
            Console.WriteLine("Étudiant " + etudiant.Prenom + " " + etudiant.Nom + " ajouté (ID: " + etudiant.Id + ")");
        }
        
        public void AfficherListeVide()
        {
            Console.WriteLine("Aucun étudiant enregistré");
        }
        
        public void AfficherListe(List<Etudiant> etudiants)
        {
            Console.WriteLine("ID    Nom                  Prenom               Note    Appreciation");
            Console.WriteLine("------------------------------------------------------------------------");
            
            foreach (var etudiant in etudiants)
            {
                Console.Write(etudiant.Id);
                Console.Write("     ");
                Console.Write(etudiant.Nom);
                
                // Espacement pour aligner
                int espaces = 20 - etudiant.Nom.Length;
                for (int i = 0; i < espaces; i++)
                {
                    Console.Write(" ");
                }
                
                Console.Write(etudiant.Prenom);
                
                espaces = 20 - etudiant.Prenom.Length;
                for (int i = 0; i < espaces; i++)
                {
                    Console.Write(" ");
                }
                
                Console.Write(etudiant.Note);
                Console.Write("     ");
                Console.WriteLine(etudiant.ObtenirAppreciation());
            }
            
            Console.WriteLine("\nTotal : " + etudiants.Count + " étudiant(s)");
        }
        
        public void AfficherListeSimple(List<Etudiant> etudiants)
        {
            Console.WriteLine("\nListe des étudiants :");
            foreach (var etudiant in etudiants)
            {
                Console.WriteLine("  " + etudiant.Id + ". " + etudiant.Prenom + " " + etudiant.Nom);
            }
        }
        
        public void AfficherDetail(Etudiant etudiant)
        {
            Console.WriteLine("\n--- Détails de l'étudiant ---");
            Console.WriteLine("ID           : " + etudiant.Id);
            Console.WriteLine("Nom          : " + etudiant.Nom);
            Console.WriteLine("Prénom       : " + etudiant.Prenom);
            Console.WriteLine("Note         : " + etudiant.Note + " / 20");
            Console.WriteLine("Appréciation : " + etudiant.ObtenirAppreciation());
        }
        
        public void AfficherMeilleur(Etudiant etudiant)
        {
            Console.WriteLine("\nLe meilleur étudiant est :");
            Console.WriteLine("Nom          : " + etudiant.Prenom + " " + etudiant.Nom);
            Console.WriteLine("Note         : " + etudiant.Note + " / 20");
            Console.WriteLine("Appréciation : " + etudiant.ObtenirAppreciation());
        }
        
        public void AfficherMoyenne(double moyenne)
        {
            Console.WriteLine("\nMoyenne de la classe : " + moyenne + " / 20");
            
            string appreciation = "";
            if (moyenne >= 16)
                appreciation = "Excellente classe !";
            else if (moyenne >= 14)
                appreciation = "Très bonne classe";
            else if (moyenne >= 12)
                appreciation = "Bonne classe";
            else if (moyenne >= 10)
                appreciation = "Classe correcte";
            else
                appreciation = "Classe à améliorer";
            
            Console.WriteLine("Appréciation : " + appreciation);
        }
    }
}
