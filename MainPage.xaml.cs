namespace AppHotel
{
    public partial class MainPage : ContentPage
    {
        public MainPage() => InitializeComponent();// Configurar eventos DIRETO no XAML vai funcionar

        // MÉTODO DO STEPPER
        private void Stepper_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblQuartos.Text = $"Quartos: {e.NewValue}";
        }

        // MÉTODO CONFIRMAR
        private void OnConfirmarClicked(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            string tipoQuarto = pkrTipoQuarto.SelectedItem?.ToString() ?? "Não selecionado";

            DisplayAlert("Reserva", $"Nome: {nome}\nTipo: {tipoQuarto}", "OK");
        }

        // MÉTODO VER RESERVAS
        private async void OnVerReservasClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReservasPage());
        }

        // MÉTODO SOBRE
        private async void OnSobreClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AboutPage());
        }
    }
}