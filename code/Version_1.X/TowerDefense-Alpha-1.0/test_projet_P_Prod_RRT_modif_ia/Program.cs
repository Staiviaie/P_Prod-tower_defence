using System;
using System.Windows.Forms;

namespace test_projet_P_Prod_RRT_modif_ia
{
    internal static class Program
    {
        #region Entry Point
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MapForm());
        }
        #endregion
    }
}