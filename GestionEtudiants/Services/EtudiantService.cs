using System.Collections.Generic;
using GestionEtudiants.Entities;

namespace GestionEtudiants.Services
{
    public class EtudiantService
    {
        private List<Etudiant> etudiants;
        private int prochainId;
        
        public EtudiantService()
        {
            etudiants = new List<Etudiant>();
            prochainId = 1;
        }
        
        // Ajouter un étudiant
        public Etudiant Ajouter(string nom, string prenom)
        {
            Etudiant nouvelEtudiant = new Etudiant
            {
                Id = prochainId,
                Nom = nom,
                Prenom = prenom,
                Note = 0 
            };
            
            etudiants.Add(nouvelEtudiant);
            prochainId++;
            
            return nouvelEtudiant;
        }
        
        public List<Etudiant> ObtenirTout()
        {
            return etudiants;
        }
        
        public Etudiant TrouverParId(int id)
        {
            foreach (Etudiant etudiant in etudiants)
            {
                if (etudiant.Id == id)
                {
                    return etudiant;
                }
            }
            return null;
        }
        
        public bool AjouterNote(int id, double note)
        {
            Etudiant etudiant = TrouverParId(id);
            
            if (etudiant == null)
                return false;
            
            etudiant.Note = note;
            return true;
        }
        
        public bool Supprimer(int id)
        {
            Etudiant etudiant = TrouverParId(id);
            
            if (etudiant == null)
                return false;
            
            etudiants.Remove(etudiant);
            return true;
        }
        
        public Etudiant TrouverMeilleur()
        {
            if (etudiants.Count == 0)
                return null;
            
            Etudiant meilleur = etudiants[0];
            
            foreach (Etudiant etudiant in etudiants)
            {
                if (etudiant.Note > meilleur.Note)
                {
                    meilleur = etudiant;
                }
            }
            
            return meilleur;
        }
        
        public double CalculerMoyenneClasse()
        {
            if (etudiants.Count == 0)
                return 0;
            
            double somme = 0;
            
            foreach (Etudiant etudiant in etudiants)
            {
                somme = somme + etudiant.Note;
            }
            
            return somme / etudiants.Count;
        }
        
               public int Compter()
        {
            return etudiants.Count;
        }
    }
}
