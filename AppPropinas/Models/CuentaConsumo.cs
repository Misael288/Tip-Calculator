
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace AppPropinas.Models
{
    public class CuentaConsumo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private decimal _importeDelConsumo;
        private decimal _numeroDePersonas;
        private decimal _porcentajeDePropina;
        private decimal _importeDePropina;
        private decimal _propinaPorPersona;
        private decimal _totalPorPersona;
        private decimal _totalDelConsumo;

        public decimal ImporteConsumo
        {
            get => _importeDelConsumo;
            set
            {
                if (_importeDelConsumo != value)
                {
                    _importeDelConsumo = value;
                    OnPropertyChanged(nameof(ImporteConsumo));
                }
            }
        }

        public decimal NumeroDePersonas
        {
            get => _numeroDePersonas;
            set
            {
                if (_numeroDePersonas != value)
                {
                    _numeroDePersonas = value;
                    OnPropertyChanged(nameof(NumeroDePersonas));
                }
            }
        }

        public decimal PorcentajeDePropinas
        {
            get => _porcentajeDePropina;
            set
            {
                if (_porcentajeDePropina != value)
                {
                    _porcentajeDePropina = value;
                    OnPropertyChanged(nameof(PorcentajeDePropinas));
                }
            }
        }

        public decimal ImporteDePropina
        {
            get => _importeDePropina;
            set
            {
                if (_importeDePropina != value)
                {
                    _importeDePropina = value;
                    OnPropertyChanged(nameof(ImporteDePropina));
                }
            }
        }

        public decimal PropinaPorPersona
        {
            get => _propinaPorPersona;
            set
            {
                if (_propinaPorPersona != value)
                {
                    _propinaPorPersona = value;
                    OnPropertyChanged(nameof(PropinaPorPersona));
                }
            }
        }

        public decimal TotalPorPersona
        {
            get => _totalPorPersona;
            set
            {
                if (_totalPorPersona != value)
                {
                    _totalPorPersona = value;
                    OnPropertyChanged(nameof(TotalPorPersona));
                }
            }
        }

        public decimal TotalDelConsumo
        {
            get => _totalDelConsumo;
            set
            {
                if (_totalDelConsumo != value)
                {
                    _totalDelConsumo = value;
                    OnPropertyChanged(nameof(TotalDelConsumo));
                }
            }
        }

        public CuentaConsumo(decimal importeConsumo, decimal porcentajeDePropina, decimal numeroDePersonas = 1)
        {
            _importeDelConsumo = importeConsumo;
            _numeroDePersonas = numeroDePersonas;
            _porcentajeDePropina = porcentajeDePropina;
        }


     
        //Método para Calcular las propinas y lo demás
            public void Calcular()
        {
            // Calcular el importe de la propina
            ImporteDePropina = ImporteConsumo * PorcentajeDePropinas / 100;

            // Calcular el total del consumo incluyendo la propina
            TotalDelConsumo = ImporteConsumo + ImporteDePropina;

            // Calcular el total por persona
            TotalPorPersona = TotalDelConsumo / NumeroDePersonas;

            // Calcular la propina por persona
            PropinaPorPersona = ImporteDePropina / NumeroDePersonas;
        }

        public void Limpiar()
        {
            ImporteConsumo = 0;
            NumeroDePersonas = 1;
            PorcentajeDePropinas = 0;
            ImporteDePropina = 0;
            TotalDelConsumo = 0;
            TotalPorPersona = 0;
            PropinaPorPersona= 0;

        }

        




        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}








