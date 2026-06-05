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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Security.Cryptography;
using Portfolio.DB;
using Portfolio.Functions;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                tbError.Text = "Введите логин и пароль";
                return;
            }

            var user = DBClass.connect.Users.FirstOrDefault(u => u.Login == login && u.IsActive == true);
            if (user == null)
            {
                tbError.Text = "Неверный логин или пользователь заблокирован";
                return;
            }

            if (user.PasswordHash != password)
            {
                tbError.Text = "Неверный пароль";
                return;
            }

            user.LastLogin = DateTime.Now;
            DBClass.connect.SaveChanges();

            Session.Login(user);

            if (Session.HasRole("Admin"))
                NavigationService.Navigate(new AdminPage());
            else
                NavigationService.Navigate(new FIOPage());
        }

    }
}
