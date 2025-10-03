using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SmartesNotes.Models
{
    public partial class AnneeScolaireModel : ObservableValidator
    {
        [ObservableProperty]
        [Required(ErrorMessage = "Le code est obligatoire")]
        [MaxLength(10, ErrorMessage = "Le code ne peut pas dépasser 10 caractères")]
        private string code;

        [ObservableProperty]
        [Required(ErrorMessage = "Le code est obligatoire")]
        private string libelle;
    }
}
