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
using Portfolio.Functions;
using System.IO;
using Portfolio.Windows;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для YchAchPage.xaml
    /// </summary>
    public partial class YchAchPage : Page
    {
        private int targetStudentId;   
        private bool isAdminOrTeacher;
        private int myStudentId;        

        public YchAchPage(int studentId)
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

            LoadAchievements();
        }

        private void LoadAchievements()
        {
            var achievements = DBClass.connect.YchebnieDostizenia
                .Where(a => a.StudentID == targetStudentId)
                .OrderByDescending(a => a.DateReceived)
                .ToList();
            dgAchievements.ItemsSource = achievements;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadAchievements();

        private void AddAchievement_Click(object sender, RoutedEventArgs e)
        {
            var window = new AchievementEditWindow(targetStudentId);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Add", "YchebnieDostizenia", window.AchievementId,
                    $"Добавлено достижение {window.AchievementTitle} для студента {targetStudentId}");
                LoadAchievements();
            }
        }

        private void EditAchievement_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgAchievements.SelectedItem as YchebnieDostizenia;
            if (selected == null)
            {
                MessageBox.Show("Выберите достижение");
                return;
            }
            
            if (!isAdminOrTeacher && selected.StudentID != myStudentId)
            {
                MessageBox.Show("Вы можете редактировать только свои достижения.");
                return;
            }
            var window = new AchievementEditWindow(targetStudentId, selected.ID);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Edit", "YchebnieDostizenia", selected.ID,
                    $"Изменено достижение {selected.Title}");
                LoadAchievements();
            }
        }

        private void DeleteAchievement_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgAchievements.SelectedItem as YchebnieDostizenia;
            if (selected == null)
            {
                MessageBox.Show("Выберите достижение");
                return;
            }
            if (!isAdminOrTeacher && selected.StudentID != myStudentId)
            {
                MessageBox.Show("Вы можете удалять только свои достижения.");
                return;
            }
            if (MessageBox.Show("Удалить достижение?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = selected.ID;
                string title = selected.Title;
                DBClass.connect.YchebnieDostizenia.Remove(selected);
                DBClass.connect.SaveChanges();
                LogHelper.Log(Session.CurrentUser?.UserID, "Delete", "YchebnieDostizenia", id, $"Удалено достижение {title}");
                LoadAchievements();
            }
        }

        private void ViewFile_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            string path = button?.Tag as string;
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
                System.Diagnostics.Process.Start(path);
            else
                MessageBox.Show("Файл не найден");
        }

        private void ShowComments_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int achievementId = (int)button.Tag;
            var window = new CommentsWindow("YchebnieDostizenia", achievementId);
            window.ShowDialog();
        }

        private void Verify_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int id = (int)button.Tag;
            var achievement = DBClass.connect.YchebnieDostizenia.Find(id);
            if (achievement != null)
            {
                bool newStatus = !achievement.IsVerified;
                achievement.IsVerified = newStatus;
                achievement.VerifiedBy = newStatus ? Session.CurrentUser?.UserID : (int?)null;
                achievement.VerifiedDate = newStatus ? DateTime.Now : (DateTime?)null;
                DBClass.connect.SaveChanges();
                LogHelper.Log(Session.CurrentUser?.UserID, "Verify", "YchebnieDostizenia", id,
                    $"Изменена верификация на {(newStatus ? "Подтверждено" : "Отклонено")}");
                LoadAchievements();
            }
        }

        private void btnLichDan_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FIOPage());
        private void btnOfDok_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OffDocPage(targetStudentId));
        private void btnVneDeya_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new VneDeyaPage(targetStudentId));
        private void btnYchMat_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new YchMatPage(targetStudentId));
    }
}