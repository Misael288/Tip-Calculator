

using AppPropinas.Models;

namespace AppPropinas
{
    public partial class MainPage : ContentPage
    {
        
        private CuentaConsumo cuenta;
        
        public MainPage()
        {
            InitializeComponent();
            //Creando la llamda del modelo .cs 
            //Se se llama cuenta
            cuenta = new CuentaConsumo(0,0);
            this.BindingContext= cuenta;

        }

        private void BottonCalcular_Clicked(object sender, EventArgs e)
        {
            //Llamando al metodo de Calcular
            cuenta.Calcular();
        }

        private void BotonLimpiar_Clicked(object sender, EventArgs e)
        {

            cuenta.Limpiar();

        }
    }
}
