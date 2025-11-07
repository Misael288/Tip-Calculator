using AppPropinas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace AppPropinas.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        private string _importeDelConsumo =string .Empty;
        [ObservableProperty]
        private string _numeroDePersonas ="1";
        [ObservableProperty]
        private string _porcentajeDePropina = string.Empty;
        [ObservableProperty]
        private string _importeDePropina =string .Empty;    
        [ObservableProperty]
        private string _propinaPorPersona =string .Empty;
        [ObservableProperty]
        private string _totalPorPersona =string .Empty;
        [ObservableProperty]
        private string _totalDelConsumo=string .Empty;

        private CuentaConsumo _cuenta;
        public MainViewModel() 
     
        { 
        
        _cuenta = new CuentaConsumo(0,0);
        
        }

        [RelayCommand]
        private void Calcular()
        {
          _cuenta.ImporteDelConsumo=Convert.ToDecimal(ImporteDelConsumo);
            _cuenta.NumeroDePersonas = Convert.ToDecimal(NumeroDePersonas);
            _cuenta.PorcentajeDePropina= Convert.ToDecimal(PorcentajeDePropina);

            ImporteDePropina = _cuenta.ImporteDePropina.ToString("C2");
            PropinaPorPersona = _cuenta.PropinaPorPersona.ToString("C2");
            TotalPorPersona =_cuenta.TotalPorPersona.ToString("C2");
            TotalDelConsumo =_cuenta.TotalDelConsumo.ToString("C2");

        }
        
        [RelayCommand]
        private void Limpiar()
        {
          ImporteDelConsumo = string .Empty;
           NumeroDePersonas ="1";
            ImporteDePropina = string .Empty;
            PropinaPorPersona=string .Empty;

            PorcentajeDePropina=string .Empty;
         
            TotalPorPersona = string.Empty;
            TotalDelConsumo =string.Empty;
           

        }

    }
}
