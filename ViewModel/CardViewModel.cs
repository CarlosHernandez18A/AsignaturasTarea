using Asignaturas.Model;
using Asignaturas.Repository;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;

namespace Asignaturas.ViewModel
{
    public partial class CardViewModel : ObservableObject
    {
        private readonly IAsignaturaRepository _repo = new AsignaturaRepository();

        private List<Asignatura> _asignaturas = new(); 
        public List<Asignatura> asignaturas
        {
            get => _asignaturas;
            set
            {
                _asignaturas = value;
                OnPropertyChanged(); 
            }
        }

        public CardViewModel()
        {
           
        }

        [RelayCommand]
        public void GetAll()
        {
            asignaturas = _repo.GetAll();
        }
    }
}