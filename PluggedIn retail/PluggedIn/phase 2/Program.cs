using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace phase_2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string databasePath = Path.Combine(
                exeDir,
                "Group12PluggedInDB.mdf"
            );

            if (!File.Exists(databasePath))
            {
                MessageBox.Show(
                    "The database file was not found:\n" + databasePath +
                    "\n\nPlease check the database file in your project.",
                    "Database File Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            AppDomain.CurrentDomain.SetData("DataDirectory", exeDir);

            Application.Run(new Group12LoginForm());
        }
    }

}
