using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartesNotes.Views;

namespace SmartesNotes.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private object? currentView;

        public MainViewModel()
        {
            CurrentView = new AccueilView();
        }
        [RelayCommand]
        private void OpenAccueil()
        {
            CurrentView = new AccueilView();
        }

        [RelayCommand]
        private void OpenClasse()
        {
            CurrentView = new ClasseManageView();
        }

        [RelayCommand]
        private void OpenMatiere()
        {
            CurrentView = new MatiereManageView();
        }

        [RelayCommand]
        private void OpenAnneeScolaire()
        {
            CurrentView = new AnneeScolaireManageView();
        }
        [RelayCommand]
        private void OpenUtilisateur()
        {
            CurrentView = new UtilisateurManageView();
        }
    }
  
}
