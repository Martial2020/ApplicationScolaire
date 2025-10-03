using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructures.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Services
{
    public class Service : IService
    {
        private readonly SmartNotesDBContext _context;
        public Service(SmartNotesDBContext context)
        {
            _context = context;
        }

        #region Annee scolaire
        public async Task<(bool Success, string Message)> AddAnneeScolaireAsync(AnneeScolaire annee)
        {
            try
            {
                _context.AnneeScolaires.Add(annee);
                _context.SaveChanges();
                return (true, $"L'année scolaire [{annee.Libelle}] a été créée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }

        }
        public async Task<(bool Success, string Message)> DeleteAnneeScolaireAsync(AnneeScolaire annee)
        {
            try
            {
                _context.RemoveRange(annee);
                _context.SaveChanges();
                return (true, $"L'année scolaire [{annee.Libelle}] a été supprimée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }


        }
        public async Task<(bool Success, string Message)> UpdateAnneeScolaireAsync(AnneeScolaire annee)
        {
            try
            {
                _context.AnneeScolaires.Update(annee);
                _context.SaveChanges();
                return (true, $"L'année scolaire [{annee.Libelle}] a été modifiée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }
        }
        public async Task<AnneeScolaire?> GetAnneeScolaireByIdAsync(string code)
        {
            return await _context.AnneeScolaires.FirstOrDefaultAsync(a => a.Code == code);
        }
        public async Task<ObservableCollection<AnneeScolaire>> GetAllAnneesScolairesAsync(string searchText)
        {
            var annees = await _context.AnneeScolaires
                    .Where(a => string.IsNullOrWhiteSpace(searchText)
                    || a.Code.Contains(searchText)
                    || a.Libelle.Contains(searchText)).ToListAsync();

            return new ObservableCollection<AnneeScolaire>(annees);
        }


        #endregion

        #region Classe
        public async Task<(bool Success, string Message)> AddClasseAsync(Classe classe)
        {
            try
            {
                _context.Classes.Add(classe);
                _context.SaveChanges();
                return (true, $"La classe [{classe.Libelle}] a été créée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }

        }
        public async Task<(bool Success, string Message)> DeleteClasseAsync(Classe classe)
        {
            try
            {
                _context.RemoveRange(classe);
                _context.SaveChanges();
                return (true, $"La classe [{classe.Libelle}] a été supprimée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }


        }
        public async Task<(bool Success, string Message)> UpdateClasseAsync(Classe classe)
        {
            try
            {
                _context.Classes.Update(classe);
                _context.SaveChanges();
                return (true, $"La classe [{classe.Libelle}] a été modifiée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }

        }
        public async Task<Classe?> GetClasseByIdAsync(string code)
        {
            return await _context.Classes.FirstOrDefaultAsync(a => a.Code == code);
        }
        public async Task<ObservableCollection<Classe>> GetAllClasseAsync(string searchText)
        {
            var classes = await _context.Classes
                    .Where(a => string.IsNullOrWhiteSpace(searchText)
                    || a.Code.Contains(searchText)
                    || a.Libelle.Contains(searchText)).ToListAsync();

            return new ObservableCollection<Classe>(classes);

        }

        #endregion

        #region Matiere

        public async Task<(bool Success, string Message)> AddMatiereAsync(Matiere matiere)
        {
            try
            {
                _context.Matieres.Add(matiere);
                _context.SaveChanges();
                return (true, $"La matière [{matiere.Libelle}] a été créée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> DeleteMatiereAsync(Matiere matiere)
        {
            try
            {
                _context.RemoveRange(matiere);
                _context.SaveChanges();
                return (true, $"La matière [{matiere.Libelle}] a été supprimée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }

        }

        public async Task<(bool Success, string Message)> UpdateMatiereAsync(Matiere matiere)
        {
            try
            {
                _context.Matieres.Update(matiere);
                _context.SaveChanges();
                return (true, $"La matière [{matiere.Libelle}] a été modifiée avec succès");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur : {ex.Message}");
            }
        }

        public async Task<Matiere?> GetMatiereByIdAsync(string code)
        {
            return await _context.Matieres.FirstOrDefaultAsync(a => a.Code == code);
        }

        public async Task<ObservableCollection<Matiere>> GetAllMatiereAsync(string searchText)
        {
            var matieres = await _context.Matieres
                   .Where(a => string.IsNullOrWhiteSpace(searchText)
                   || a.Code.Contains(searchText)
                   || a.Libelle.Contains(searchText)).ToListAsync();

            return new ObservableCollection<Matiere>(matieres);

        }
        #endregion

        #region Utilisateurs
        #endregion
    }
}