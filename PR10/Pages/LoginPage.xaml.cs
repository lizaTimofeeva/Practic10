using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PR10.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Window
    {
        public static Users CurrentUser { get; set; }
        public LoginPage()
        {
            InitializeComponent();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            using (pr_10Entities2 db = new pr_10Entities2())
            {
                var user = db.Users.FirstOrDefault(u =>
                    u.Email == EmailBox.Text &&
                    u.Password == PasswordBox.Password);

                if (user == null)
                {
                    MessageBox.Show("Неверная почта или пароль");
                    return;
                }

                CurrentUser = user;

                MessageBox.Show("Вы успешно вошли!");
                Close();
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterPage page = new RegisterPage();
            page.ShowDialog();
        }
    }
}
