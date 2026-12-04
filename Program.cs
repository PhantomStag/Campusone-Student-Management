using System;
using System.Windows.Forms;
using CampusOneDigitalAcademy.Data;
using CampusOneDigitalAcademy.Forms;

namespace CampusOneDigitalAcademy
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Auto-initialize SQL Server / LocalDB database & tables
            DatabaseInitializer.InitializeDatabase();

            // Run Login Form
            Application.Run(new LoginForm());
        }
    }
}