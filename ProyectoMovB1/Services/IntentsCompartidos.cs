using ProyectoMovB1.Pages;

namespace ProyectoMovB1.Services
{
    /// <summary>Dato que otra app compartió con la nuestra mediante un Intent SEND.</summary>
    public sealed record DatoCompartido(string? Texto, byte[]? Imagen, string? Uri, string Mime, DateTime Recibido)
    {
        public bool EsImagen => Mime.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

        public static DatoCompartido DeTexto(string texto, string mime) =>
            new(texto, null, null, mime, DateTime.Now);

        public static DatoCompartido DeImagen(byte[]? bytes, string uri, string mime) =>
            new(null, bytes, uri, mime, DateTime.Now);
    }

    /// <summary>
    /// Punto de encuentro entre la Activity nativa (que recibe el Intent) y la interfaz MAUI.
    /// Guarda el último dato recibido para que la página lo muestre aunque todavía no exista
    /// (arranque en frío) y avisa con un evento si ya está abierta (app en segundo plano).
    /// </summary>
    public static class IntentsCompartidos
    {
        private static bool pendienteDeMostrar;

        public static DatoCompartido? Ultimo { get; private set; }

        public static event Action<DatoCompartido>? DatoRecibido;

        public static void Recibir(DatoCompartido dato)
        {
            Ultimo = dato;
            pendienteDeMostrar = true;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                DatoRecibido?.Invoke(dato);
                _ = MostrarSiHayPendienteAsync();
            });
        }

        /// <summary>Lleva al usuario a la pestaña de Intents entrantes si llegó algo nuevo.</summary>
        public static async Task MostrarSiHayPendienteAsync()
        {
            if (!pendienteDeMostrar || Shell.Current is not { } shell)
                return;

            pendienteDeMostrar = false;

            // Si la página ya está visible, el evento DatoRecibido la actualiza.
            if (shell.CurrentPage is IntentsPage)
                return;

            try
            {
                await shell.GoToAsync($"{nameof(IntentsPage)}?pestana=entrantes");
            }
            catch (Exception)
            {
                // El Shell aún no está listo (arranque en frío): MainPage lo reintenta al aparecer.
                pendienteDeMostrar = true;
            }
        }
    }
}
