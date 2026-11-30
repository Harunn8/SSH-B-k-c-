using SSH_Bükücü.Services;
using SSH_Bükücü.Services.Base;

namespace SSH_Bükücü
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

            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            ConnectionService connectionService = new ConnectionService();

            ConnectionPage form = new ConnectionPage(connectionService);

            connectionService.SetForm(form);

            Application.Run(new ConnectionPage(connectionService));
        }
    }
}