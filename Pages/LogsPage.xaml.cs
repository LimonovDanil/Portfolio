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
    /// Логика взаимодействия для LogsPage.xaml
    /// </summary>
    public partial class LogsPage : Page
    {
        private List<Logs> allLogs;

        public LogsPage()
        {
            InitializeComponent();
            LoadLogs();
        }

        private void LoadLogs()
        {
            allLogs = DBClass.connect.Logs
                .OrderByDescending(l => l.CreatedAt)
                .ToList();
            ApplyFilters(null, null);
        }

        private void ApplyFilters(object sender, RoutedEventArgs e)
        {
            var query = allLogs.AsQueryable();


            string search = tbSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(l => (l.Details != null && l.Details.ToLower().Contains(search)) ||
                                         (l.TargetTable != null && l.TargetTable.ToLower().Contains(search)) ||
                                         (l.Users.Login != null && l.Users.Login.ToLower().Contains(search)));
            }

  
            string selectedAction = (cmbActionType.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (selectedAction != "Все")
                query = query.Where(l => l.ActionType == selectedAction);

            string selectedTable = (cmbTable.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (selectedTable != "Все")
                query = query.Where(l => l.TargetTable == selectedTable);

            dgLogs.ItemsSource = query.ToList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadLogs();
        }

        private void ClearOldLogs_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить все логи старше 30 дней? Это действие необратимо.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var oldLogs = DBClass.connect.Logs.Where(l => l.CreatedAt < DateTime.Now.AddDays(-30));
                DBClass.connect.Logs.RemoveRange(oldLogs);
                DBClass.connect.SaveChanges();
                LoadLogs();
                LogHelper.Log(Session.CurrentUser?.UserID, "Delete", "Logs", null, "Очищены логи старше 30 дней");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
