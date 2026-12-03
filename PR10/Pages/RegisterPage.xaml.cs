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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Window
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            using (pr_10Entities2 db = new pr_10Entities2())
            {
                var existingUser = db.Users.FirstOrDefault(u => u.Email == EmailBox.Text);

                if (existingUser != null)
                {
                    MessageBox.Show("Пользователь с такой почтой уже существует");
                    return;
                }

                Users user = new Users
                {
                    Name = NameBox.Text,
                    Email = EmailBox.Text,
                    Password = PasswordBox.Password
                };

                db.Users.Add(user);
                db.SaveChanges();

                MessageBox.Show("Регистрация прошла успешно!");
                Close();
            }
        }
    }
}
