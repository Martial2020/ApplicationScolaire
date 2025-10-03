using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Infrastructures.DataAccess;
using Infrastructures.Services;
using SmartesNotes.Models;

namespace SmartesNotes.ViewModels
{
    partial class AnneeScolaireViewModel : ObservableObject
    {
        #region proprietes

        private readonly IService _service;

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private AnneeScolaireModel dataItem;

        [ObservableProperty]
        private bool isEnabledCode=true;

        [ObservableProperty]
        private bool isEnabledLibelle = true;

        #endregion
        public AnneeScolaireViewModel()
        {
            
        }
    }
}
