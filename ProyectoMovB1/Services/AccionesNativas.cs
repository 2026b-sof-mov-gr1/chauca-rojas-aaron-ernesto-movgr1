namespace ProyectoMovB1.Services
{
    /// <summary>
    /// Fachada multiplataforma de los Intents salientes. La implementación real vive en
    /// Platforms/Android/IntentsAndroid.cs; en las demás plataformas no existen los Intents.
    /// </summary>
    public static class AccionesNativas
    {
        public static void IniciarDial(string numero)
        {
#if ANDROID
            IntentsAndroid.IniciarDial(numero);
#else
            throw new PlatformNotSupportedException("Los Intents nativos solo existen en Android.");
#endif
        }

        public static Task<byte[]?> TomarFotoAsync()
        {
#if ANDROID
            return IntentsAndroid.TomarFotoAsync();
#else
            throw new PlatformNotSupportedException("Los Intents nativos solo existen en Android.");
#endif
        }
    }
}
