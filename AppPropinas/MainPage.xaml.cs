

namespace AppPropinas
{
    public partial class MainPage : ContentPage
    {
        

        
        public MainPage()
        {
            InitializeComponent();
        }

        private void BottonCalcular_Clicked(object sender, EventArgs e)
        {

            decimal _porcetaje, numPersona, consumo, PorcentajePropinas;
            decimal totaltipsP,TotalP,totalCompleto;

            consumo = decimal.Parse(EntryImporteConsumo.Text);

            numPersona = decimal.Parse(EntryNumeroPersonas.Text);

            _porcetaje=decimal.Parse(EntryPorcetajePropinas.Text);


            PorcentajePropinas = ((consumo * _porcetaje) / 100);
            totaltipsP = PorcentajePropinas / numPersona;
          
            totalCompleto = PorcentajePropinas + consumo;
            TotalP = totalCompleto / numPersona;



            LabelImportePropina.Text="$"+PorcentajePropinas.ToString("G4");
            LabelPropinaPersona.Text="$"+totaltipsP.ToString("G4");
            LabelTotal.Text="$" + totalCompleto.ToString("G4");
            LabelTotalPropinaPersona.Text="$" + TotalP.ToString("G4");

        }

        private void BotonLimpiar_Clicked(object sender, EventArgs e)
        {

            LabelImportePropina.Text = "";
            LabelPropinaPersona.Text = "";
            LabelTotal.Text = "";
            LabelTotalPropinaPersona.Text = "";
            EntryImporteConsumo.Text = "";
            EntryNumeroPersonas.Text = "";

            EntryPorcetajePropinas.Text = "";



        }
    }
}
