using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Infrastructures.DataAccess;
using Infrastructures.Services;
using Microsoft.Extensions.DependencyInjection;
using SmartesNotes.Views;

namespace SmartesNotes.ViewModels
{
    public partial class AnneeScolaireManageViewModel : ObservableObject
    {
        #region proprietes
   
        private readonly IService _service;
        [ObservableProperty]
        private ObservableCollection<AnneeScolaire> annees = new();

        [ObservableProperty]
        private string searchText;
        #endregion

        #region Constructeur
        public AnneeScolaireManageViewModel()
        {
            _service = App.ServiceProvider.GetRequiredService<IService>();
            _ = LoadAnneesAsync();
        }
        #endregion

        #region Functions
        public async Task LoadAnneesAsync()
        {
            Annees = await _service.GetAllAnneesScolairesAsync(SearchText);
        }
        // 🔑 Appelé automatiquement quand SearchText change
        partial void OnSearchTextChanged(string value)
        {
            _ = LoadAnneesAsync(); // on recharge la liste
        }
        #endregion

        #region Command
        [RelayCommand]
        private void OpenAnneeScolaire()
        {
            var vm = new AnneeScolaireViewModel();
            vm.Title = "Ajouter";

            var fenetre = new AnneeScolaireView
            {
                DataContext = vm
            };
            fenetre.ShowDialog();
        }
        #endregion
    }
}
