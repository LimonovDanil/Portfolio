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
using Portfolio.Pages;
using System.Collections.ObjectModel;
using Portfolio.DB;
using Portfolio.Windows;
using Portfolio.Functions;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для VneDeyaPage.xaml
    /// </summary>
    public partial class VneDeyaPage : Page
    {
        private int targetStudentId;  
        private bool isAdminOrTeacher;
        private int myStudentId;      

        public VneDeyaPage(int studentId)
        {
            InitializeComponent();
            targetStudentId = studentId;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            isAdminOrTeacher = Session.HasRole("Admin") || Session.HasRole("Teacher");
            var currentUser = Session.CurrentUser;

            if (!isAdminOrTeacher)
            {
                var myStudent = DBClass.connect.LichnayaInfo.FirstOrDefault(s => s.UserID == currentUser.UserID);
                if (myStudent == null)
                {
                    MessageBox.Show("Ваша учётная запись не привязана к студенту. Обратитесь к администратору.");
                    NavigationService.GoBack();
                    return;
                }
                myStudentId = myStudent.ID;
                if (targetStudentId != myStudentId)
                {
                    targetStudentId = myStudentId;
                }
                colVerify.Visibility = Visibility.Collapsed;
            }
            else
            {
                colVerify.Visibility = Visibility.Visible;
            }

            LoadActivities();
        }

        private void LoadActivities()
        {
            var activities = DBClass.connect.VneychebnayaDeyatelnost
                .Where(a => a.StudentID == targetStudentId)
                .OrderByDescending(a => a.DateEvent)
                .ToList();
            dgActivities.ItemsSource = activities;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadActivities();

        private void AddActivity_Click(object sender, RoutedEventArgs e)
        {
            var window = new ActivityEditWindow(targetStudentId);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Add", "VneychebnayaDeyatelnost", window.ActivityId,
                    $"Добавлено мероприятие {window.ActivityTitle} для студента {targetStudentId}");
                LoadActivities();
            }
        }

        private void EditActivity_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgActivities.SelectedItem as VneychebnayaDeyatelnost;
            if (selected == null)
            {
                MessageBox.Show("Выберите мероприятие");
                return;
            }
            if (!isAdminOrTeacher && selected.StudentID != myStudentId)
            {
                MessageBox.Show("Вы можете редактировать только свои мероприятия.");
                return;
            }
            var window = new ActivityEditWindow(targetStudentId, selected.ID);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Edit", "VneychebnayaDeyatelnost", selected.ID,
                    $"Изменено мероприятие {selected.Title}");
                LoadActivities();
            }
        }

        private void DeleteActivity_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgActivities.SelectedItem as VneychebnayaDeyatelnost;
            if (selected == null)
            {
                MessageBox.Show("Выберите мероприятие");
                return;
            }
            if (!isAdminOrTeacher && selected.StudentID != myStudentId)
            {
                MessageBox.Show("Вы можете удалять только свои мероприятия.");
                return;
            }
            if (MessageBox.Show("Удалить мероприятие?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = selected.ID;
                string title = selected.Title;
                DBClass.connect.VneychebnayaDeyatelnost.Remove(selected);
                DBClass.connect.SaveChanges();
                LogHelper.Log(Session.CurrentUser?.UserID, "Delete", "VneychebnayaDeyatelnost", id, $"Удалено мероприятие {title}");
                LoadActivities();
            }
        }

        private void ViewFile_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            string path = button?.Tag as string;
            if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
                System.Diagnostics.Process.Start(path);
            else
                MessageBox.Show("Файл не найден");
        }

        private void ShowComments_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int activityId = (int)button.Tag;
            var window = new CommentsWindow("VneychebnayaDeyatelnost", activityId);
            window.ShowDialog();
        }

        private void Verify_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int id = (int)button.Tag;
            var activity = DBClass.connect.VneychebnayaDeyatelnost.Find(id);
            if (activity != null)
            {
                bool newStatus = !activity.IsVerified;
                activity.IsVerified = newStatus;
                DBClass.connect.SaveChanges();
                LogHelper.Log(Session.CurrentUser?.UserID, "Verify", "VneychebnayaDeyatelnost", id,
                    $"Изменена верификация на {(newStatus ? "Подтверждено" : "Отклонено")}");
                LoadActivities();
            }
        }

        private void btnLichDan_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FIOPage());
        private void btnOfDok_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OffDocPage(targetStudentId));
        private void btnYchDos_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new YchAchPage(targetStudentId));
        private void btnYchMat_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new YchMatPage(targetStudentId));
    }
}
