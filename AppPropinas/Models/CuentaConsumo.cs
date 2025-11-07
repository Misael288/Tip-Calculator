
using System.ComponentModel;



namespace AppPropinas.Models
{
    public class CuentaConsumo 
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public decimal ImporteDelConsumo { get; set; }
        public decimal NumeroDePersonas { get; set; }
        public decimal PorcentajeDePropina { get; set; }
        public decimal ImporteDePropina => ImporteDelConsumo * PorcentajeDePropina / 100;
        public decimal PropinaPorPersona => ImporteDePropina / NumeroDePersonas;
        public decimal TotalPorPersona => TotalDelConsumo / NumeroDePersonas;
        public decimal TotalDelConsumo => ImporteDelConsumo + ImporteDePropina;



        public CuentaConsumo(
            decimal importeDelConsumo, 
            decimal porcentajeDePropina, 
            decimal numeroDePersonas = 1)
        {
            ImporteDelConsumo = importeDelConsumo;
            NumeroDePersonas = numeroDePersonas;
           PorcentajeDePropina = porcentajeDePropina;
        }

    }
}








