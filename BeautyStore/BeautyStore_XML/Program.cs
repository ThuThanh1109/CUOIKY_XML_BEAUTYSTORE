using System;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var login = new Login())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                    using (var main = new MainForm(login.UserId, login.FullName, login.IsAdmin))
                    {
                        Application.Run(main);
                        if (!main.Logout)
                            return;
                    }
                }
            }
        }
    }
}
