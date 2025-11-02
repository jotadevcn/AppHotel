namespace AppHotel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnStepperValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblQuartos.Text = $"Quartos: {e.NewValue}";
        }

        private void OnConfirmarClicked(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            int quartos = (int)((Stepper)sender).Value;
            DateTime entrada = dtpEntrada.Date;
            DateTime saida = dtpSaida.Date;
            string tipoQuarto = pkrTipoQuarto.SelectedItem?.ToString() ?? "Não selecionado";

            DisplayAlert("Reserva Confirmada",
                       $"Hóspede: {nome}\nQuartos: {quartos}\nEntrada: {entrada:dd/MM/yyyy}\nSaída: {saida:dd/MM/yyyy}\nTipo: {tipoQuarto}",
                       "OK");
        }

        // MÉTODO NOVO - Navegação para tela Sobre
        private async void OnSobreClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AboutPage());
        }
    }
}