using ProyectoMovB1.Pages;
using ProyectoMovB1.Services;

namespace ProyectoMovB1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Si la app arrancó desde "Compartir", ir directo a los Intents entrantes.
            await IntentsCompartidos.MostrarSiHayPendienteAsync();
        }

        private async void OnIntentsTapped(object? sender, TappedEventArgs e) =>
            await Shell.Current.GoToAsync(nameof(IntentsPage));

        private async void OnVerPedidosTapped(object? sender, TappedEventArgs e) =>
            await Shell.Current.GoToAsync(nameof(PedidosPage));

        private async void OnComprarTapped(object? sender, TappedEventArgs e) =>
            await Shell.Current.GoToAsync(nameof(MenuPage));

        private async void OnAjustesClicked(object? sender, EventArgs e) =>
            await Shell.Current.GoToAsync(nameof(CuentaPage));
    }
}
