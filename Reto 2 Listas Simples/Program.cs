namespace Reto_2_Listas_Simples
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmRutaTesoro());
        }
    }
}
