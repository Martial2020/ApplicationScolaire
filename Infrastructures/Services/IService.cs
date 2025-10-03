using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructures.DataAccess;

namespace Infrastructures.Services
{
    public interface IService
    {
        #region Annee scolaire
        Task<(bool Success, string Message)> AddAnneeScolaireAsync(AnneeScolaire classe);
        Task<(bool Success, string Message)> UpdateAnneeScolaireAsync(AnneeScolaire classe);
        Task<(bool Success, string Message)> DeleteAnneeScolaireAsync(AnneeScolaire classe);
        Task<AnneeScolaire?> GetAnneeScolaireByIdAsync(string code);
        Task<ObservableCollection<AnneeScolaire>> GetAllAnneesScolairesAsync(string searchText);
        #endregion

        #region Classe
        Task<(bool Success, string Message)> AddClasseAsync(Classe classe);
        Task<(bool Success, string Message)> DeleteClasseAsync(Classe classe);
        Task<(bool Success, string Message)> UpdateClasseAsync(Classe classe);
        Task<Classe?> GetClasseByIdAsync(string code);
        Task<ObservableCollection<Classe>> GetAllClasseAsync(string searchText);
        #endregion

        #region Matiere
        Task<(bool Success, string Message)> AddMatiereAsync(Matiere matiere);
        Task<(bool Success, string Message)> DeleteMatiereAsync(Matiere matiere);
        Task<(bool Success, string Message)> UpdateMatiereAsync(Matiere matiere);
        Task<Matiere?> GetMatiereByIdAsync(string code);
        Task<ObservableCollection<Matiere>> GetAllMatiereAsync(string searchText);
        #endregion
    }
}
