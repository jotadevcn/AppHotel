namespace AppHotel
{
    public partial class ReservasPage : ContentPage
    {
        public ReservasPage() => InitializeComponent();

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}