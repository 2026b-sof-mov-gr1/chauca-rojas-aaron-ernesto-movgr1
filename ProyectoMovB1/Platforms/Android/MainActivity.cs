using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.View;

namespace ProyectoMovB1
{
    // Name fijo: la Activity se declara completa (tema, launchMode, configChanges e
    // <intent-filter>) en Platforms/Android/AndroidManifest.xml.
    [Activity(Name = "com.companyname.proyectomovb1.MainActivity")]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Fondo blanco en las pantallas: íconos oscuros en la barra de estado y navegación.
            if (Window?.DecorView is { } decor
                && WindowCompat.GetInsetsController(Window, decor) is { } controller)
            {
                controller.AppearanceLightStatusBars = true;
                controller.AppearanceLightNavigationBars = true;
            }

            // Arranque en frío: la app se abrió desde "Compartir".
            if (savedInstanceState is null)
                IntentsAndroid.ProcesarIntentEntrante(this, Intent);
        }

        // La app ya estaba abierta (en segundo plano) y se compartió algo nuevo.
        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            Intent = intent;
            IntentsAndroid.ProcesarIntentEntrante(this, intent);
        }

        // Regreso de la cámara nativa (ACTION_IMAGE_CAPTURE).
        protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
        {
            base.OnActivityResult(requestCode, resultCode, data);
            IntentsAndroid.ProcesarResultado(requestCode, resultCode, data);
        }
    }
}
