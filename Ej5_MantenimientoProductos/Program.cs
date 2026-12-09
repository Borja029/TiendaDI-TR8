using Microsoft.Extensions.Configuration;

namespace TiendaDI
{
    internal static class Program
    {
        public static IConfiguration Config { get; private set; } = null!;

        [STAThread]
        static void Main()
        {

            // para que me funcionen los .exe de (3-single y 4 r2r)
            string basePath = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;

            Config = new ConfigurationBuilder()
            .SetBasePath(basePath) // aqui lo pongo 
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddUserSecrets(typeof(Program).Assembly, optional: true)
            .AddEnvironmentVariables("TIENDADI_")
            .Build();

            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMantenimientoProductos());
        }
    }
    
}
