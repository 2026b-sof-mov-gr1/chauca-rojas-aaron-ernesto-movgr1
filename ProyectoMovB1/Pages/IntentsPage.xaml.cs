using ProyectoMovB1.Services;

namespace ProyectoMovB1.Pages
{
    [QueryProperty(nameof(Pestana), "pestana")]
    public partial class IntentsPage : ContentPage
    {
        public IntentsPage()
        {
            InitializeComponent();
            MostrarPestana(entrantes: false);
        }

        /// <summary>Permite abrir la página directamente en la pestaña "entrantes".</summary>
        public string? Pestana
        {
            set => MostrarPestana(entrantes: value == "entrantes");
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            IntentsCompartidos.DatoRecibido += OnDatoRecibido;

            if (IntentsCompartidos.Ultimo is { } dato)
                Renderizar(dato);
        }

        protected override void OnDisappearing()
        {
            IntentsCompartidos.DatoRecibido -= OnDatoRecibido;
            base.OnDisappearing();
        }

        // ---------- Pestañas ----------

        private void OnTabSalientesClicked(object? sender, EventArgs e) => MostrarPestana(entrantes: false);

        private void OnTabEntrantesClicked(object? sender, EventArgs e) => MostrarPestana(entrantes: true);

        private void MostrarPestana(bool entrantes)
        {
            PanelSalientes.IsVisible = !entrantes;
            PanelEntrantes.IsVisible = entrantes;
            PintarTab(TabSalientes, !entrantes);
            PintarTab(TabEntrantes, entrantes);
        }

        private static void PintarTab(Button tab, bool activa)
        {
            tab.BackgroundColor = activa ? (Color)Application.Current!.Resources["AzulMarino"] : Colors.Transparent;
            tab.TextColor = activa ? Colors.White : (Color)Application.Current!.Resources["AzulMarino"];
        }

        // ---------- Sección A: Intents salientes ----------

        private async void OnIniciarDialClicked(object? sender, EventArgs e)
        {
            var numero = TelefonoEntry.Text?.Trim() ?? string.Empty;
            if (numero.Length == 0)
            {
                await DisplayAlertAsync("Teléfono", "Escribe un número para marcar.", "OK");
                return;
            }

            try
            {
                AccionesNativas.IniciarDial(numero);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("No se pudo abrir el marcador", ex.Message, "OK");
            }
        }

        private async void OnTomarFotoClicked(object? sender, EventArgs e)
        {
            try
            {
                // La app queda a la espera hasta que la cámara nativa devuelve el resultado.
                var bytes = await AccionesNativas.TomarFotoAsync();
                if (bytes is null)
                    return; // El usuario canceló.

                MiniaturaImage.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                MiniaturaVaciaLabel.IsVisible = false;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("No se pudo abrir la cámara", ex.Message, "OK");
            }
        }

        // ---------- Sección B: Intents entrantes ----------

        private void OnDatoRecibido(DatoCompartido dato)
        {
            MostrarPestana(entrantes: true);
            Renderizar(dato);
        }

        private void Renderizar(DatoCompartido dato)
        {
            var hora = dato.Recibido.ToString("HH:mm:ss");

            if (dato.EsImagen)
            {
                // Validación: el dato actual es binario, se limpia el texto.
                TextoRecibidoLabel.Text = "[Archivo binario: el dato actual es una imagen]";
                TextoRecibidoLabel.FontAttributes = FontAttributes.Italic;

                if (dato.Imagen is { } bytes)
                {
                    ImagenRecibida.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                    ImagenVaciaLabel.IsVisible = false;
                    EstadoSpan.Text = $"imagen recibida ({dato.Mime}) a las {hora}";
                }
                else
                {
                    ImagenRecibida.Source = null;
                    ImagenVaciaLabel.Text = "No se pudo leer la imagen compartida.";
                    ImagenVaciaLabel.IsVisible = true;
                    EstadoSpan.Text = $"error al leer la imagen ({hora})";
                }

                UriLabel.Text = $"Uri: {dato.Uri}";
                UriLabel.IsVisible = true;
            }
            else
            {
                // Validación: el dato actual es texto, se limpia la imagen.
                TextoRecibidoLabel.Text = string.IsNullOrWhiteSpace(dato.Texto) ? "(texto vacío)" : dato.Texto;
                TextoRecibidoLabel.FontAttributes = FontAttributes.None;

                ImagenRecibida.Source = null;
                ImagenVaciaLabel.Text = "[Sin imagen: el dato actual es texto]";
                ImagenVaciaLabel.IsVisible = true;

                UriLabel.IsVisible = false;
                EstadoSpan.Text = $"texto recibido a las {hora}";
            }
        }
    }
}
