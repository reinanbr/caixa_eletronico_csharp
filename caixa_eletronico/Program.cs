using caixa_eletronico.Data;

namespace caixa_eletronico
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Inicializar banco de dados e popular com dados fictícios
            var dbHelper = new DatabaseHelper();
            DatabaseSeeder.SeedDatabase(dbHelper);

            Application.Run(new Form1());
        }
    }
}