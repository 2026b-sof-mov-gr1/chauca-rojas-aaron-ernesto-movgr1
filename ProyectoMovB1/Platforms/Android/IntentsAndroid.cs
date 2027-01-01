using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Provider;
using Android.Runtime;
using ProyectoMovB1.Services;

namespace ProyectoMovB1
{
    /// <summary>Uso directo de la clase Intent del SDK de Android.</summary>
    public static class IntentsAndroid
    {
        private const int CodigoCamara = 1001;
        private static TaskCompletionSource<byte[]?>? esperaFoto;

        private static Activity ActividadActual =>
            Platform.CurrentActivity ?? throw new InvalidOperationException("No hay una Activity activa.");

        // ---------- Sección A: Intents salientes ----------

        /// <summary>Intent.ACTION_DIAL con el número empaquetado en un URI tel:</summary>
        public static void IniciarDial(string numero)
        {
            var uri = Android.Net.Uri.Parse("tel:" + Android.Net.Uri.Encode(numero));
            var intent = new Intent(Intent.ActionDial, uri);
            ActividadActual.StartActivity(intent);
        }

        /// <summary>
        /// MediaStore.ACTION_IMAGE_CAPTURE con retorno de datos (Activity Result).
        /// La tarea queda en espera hasta que MainActivity.OnActivityResult la complete.
        /// </summary>
        public static Task<byte[]?> TomarFotoAsync()
        {
            esperaFoto?.TrySetResult(null);
            var espera = new TaskCompletionSource<byte[]?>();
            esperaFoto = espera;

            try
            {
                var intent = new Intent(MediaStore.ActionImageCapture);
                ActividadActual.StartActivityForResult(intent, CodigoCamara);
            }
            catch
            {
                esperaFoto = null;
                throw;
            }

            return espera.Task;
        }

        /// <summary>Llamado desde MainActivity.OnActivityResult. Extrae la miniatura (Bitmap "data").</summary>
        public static void ProcesarResultado(int requestCode, Result resultCode, Intent? data)
        {
            if (requestCode != CodigoCamara)
                return;

            var espera = esperaFoto;
            esperaFoto = null;
            if (espera is null)
                return;

            if (resultCode != Result.Ok || data is null
                || ObtenerParcelable<Bitmap>(data, "data") is not { } miniatura)
            {
                espera.TrySetResult(null);
                return;
            }

            using var ms = new MemoryStream();
            miniatura.Compress(Bitmap.CompressFormat.Png!, 100, ms);
            espera.TrySetResult(ms.ToArray());
        }

        // ---------- Sección B: Intents entrantes ----------

        /// <summary>
        /// Inspecciona el Intent de arranque (OnCreate) o el que llega con la app abierta (OnNewIntent).
        /// Si es un ACTION_SEND de texto o imagen, lo entrega a la interfaz MAUI.
        /// </summary>
        public static void ProcesarIntentEntrante(Activity actividad, Intent? intent)
        {
            if (intent?.Action != Intent.ActionSend)
                return;

            var tipo = intent.Type ?? string.Empty;

            if (tipo.StartsWith("text/", StringComparison.OrdinalIgnoreCase))
            {
                var texto = intent.GetStringExtra(Intent.ExtraText)
                            ?? intent.GetStringExtra(Intent.ExtraSubject)
                            ?? string.Empty;
                IntentsCompartidos.Recibir(DatoCompartido.DeTexto(texto, tipo));
            }
            else if (tipo.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                var uri = ObtenerParcelable<Android.Net.Uri>(intent, Intent.ExtraStream)
                          ?? intent.ClipData?.GetItemAt(0)?.Uri;
                if (uri is null)
                    return;

                IntentsCompartidos.Recibir(DatoCompartido.DeImagen(LeerBytes(actividad, uri), uri.ToString() ?? string.Empty, tipo));
            }

            // Marca el Intent como consumido para no procesarlo dos veces.
            intent.SetAction(null);
        }

        /// <summary>Lee el contenido del URI content://... mientras dura el permiso temporal de lectura.</summary>
        private static byte[]? LeerBytes(Activity actividad, Android.Net.Uri uri)
        {
            try
            {
                using var entrada = actividad.ContentResolver?.OpenInputStream(uri);
                if (entrada is null)
                    return null;

                using var ms = new MemoryStream();
                entrada.CopyTo(ms);
                return ms.ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"No se pudo leer {uri}: {ex.Message}");
                return null;
            }
        }

        private static T? ObtenerParcelable<T>(Intent intent, string clave) where T : Java.Lang.Object
        {
            Java.Lang.Object? valor;
            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                valor = intent.GetParcelableExtra(clave, Java.Lang.Class.FromType(typeof(T)));
            }
            else
            {
#pragma warning disable CA1422, CS0618 // API obsoleta desde Android 13, necesaria para versiones anteriores
                valor = intent.GetParcelableExtra(clave);
#pragma warning restore CA1422, CS0618
            }

            return valor?.JavaCast<T>();
        }
    }
}
