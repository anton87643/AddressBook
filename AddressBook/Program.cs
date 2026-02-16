using System;
using System.Windows.Forms;

namespace AddressBook
{
    static class Program
    {
        // Хранит ID текущего пользователя после входа
        public static int CurrentUserId;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Показываем форму логина
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // После успешного входа запускаем основную форму
                Application.Run(new MainForm());
            }
        }
    }
}
