

using AppPropinas.Models;
using AppPropinas.ViewModels;

namespace AppPropinas
{
    public partial class MainPage : ContentPage
    {

        private MainViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();
            //Creando la llamda del modelo .cs 
            //Se se llama cuenta
            _viewModel = new MainViewModel();
            this.BindingContext = _viewModel;




        }
    }
}
