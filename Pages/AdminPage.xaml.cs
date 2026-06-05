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
using Portfolio.DB;
using Portfolio.Functions;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private List<Users> allUsers;

        public AdminPage()
        {
            InitializeComponent();
            LoadUsers();
            LoadLogs();
        }

        private void LoadUsers()
        {
            allUsers = DBClass.connect.Users.ToList();
            ApplyUserFilter();
        }

        private void ApplyUserFilter()
        {
            string search = tbUserSearch.Text.Trim();
            var filtered = allUsers.Where(u => u.Login.Contains(search)).ToList();
            dgUsers.ItemsSource = filtered;
        }

        private void tbUserSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyUserFilter();

        private void LoadLogs()
        {
            var logs = DBClass.connect.Logs.OrderByDescending(l => l.CreatedAt).ToList();
            dgLogs.ItemsSource = logs;
        }

        private void cmbLogFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string filter = (cmbLogFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
            IQueryable<Logs> query = DBClass.connect.Logs;

            if (filter != "Все действия")
                query = query.Where(l => l.ActionType == filter);

            var logs = query.OrderByDescending(l => l.CreatedAt).ToList();
            dgLogs.ItemsSource = logs;
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
    
            MessageBox.Show("Функция добавления пользователя – реализуется отдельно");
        }

        private void EditRoles_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgUsers.SelectedItem as Users;
            if (selected == null) return;
       
            MessageBox.Show($"Редактирование ролей для {selected.Login}");
        }

        private void BlockUser_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgUsers.SelectedItem as Users;
            if (selected == null) return;
            selected.IsActive = !selected.IsActive;
            DBClass.connect.SaveChanges();
            LoadUsers();
        }

        private void ToMain_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new FIOPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (Session.IsAuthenticated)
                LogHelper.Log(Session.CurrentUser.UserID, "Logout", null, null, "Выход из системы");
            Session.Logout();
            NavigationService.Navigate(new LoginPage());
        }
    }
}
