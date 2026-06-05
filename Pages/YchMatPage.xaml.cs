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
using Portfolio.Windows;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для YchMatPage.xaml
    /// </summary>
    public partial class YchMatPage : Page
    {
        private int targetStudentId;
        private bool isAdminOrTeacher;
        private int myStudentId;

        public YchMatPage(int studentId)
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
                btnAdd.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
            }
            else
            {
                btnAdd.Visibility = Visibility.Visible;
                btnEdit.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }

            LoadGrades();
        }

        private void LoadGrades()
        {
            var grades = DBClass.connect.YchebnieMateriali
                .Where(g => g.StudentID == targetStudentId)
                .OrderBy(g => g.Semester)
                .ThenBy(g => g.DisciplineName)
                .ToList();
            dgGrades.ItemsSource = grades;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadGrades();

        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdminOrTeacher) return;
            var window = new GradeEditWindow(targetStudentId);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Add", "YchebnieMateriali", window.GradeId,
                    $"Добавлена оценка по дисциплине {window.DisciplineName} для студента {targetStudentId}");
                LoadGrades();
            }
        }

        private void EditGrade_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdminOrTeacher) return;
            var selected = dgGrades.SelectedItem as YchebnieMateriali;
            if (selected == null)
            {
                MessageBox.Show("Выберите оценку");
                return;
            }
            var window = new GradeEditWindow(targetStudentId, selected.ID);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Edit", "YchebnieMateriali", selected.ID,
                    $"Изменена оценка по дисциплине {selected.DisciplineName}");
                LoadGrades();
            }
        }

        private void DeleteGrade_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdminOrTeacher) return;
            var selected = dgGrades.SelectedItem as YchebnieMateriali;
            if (selected == null)
            {
                MessageBox.Show("Выберите оценку");
                return;
            }
            if (MessageBox.Show("Удалить запись об оценке?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = selected.ID;
                string discipline = selected.DisciplineName;
                DBClass.connect.YchebnieMateriali.Remove(selected);
                DBClass.connect.SaveChanges();
                LogHelper.Log(Session.CurrentUser?.UserID, "Delete", "YchebnieMateriali", id, $"Удалена оценка по дисциплине {discipline}");
                LoadGrades();
            }
        }

        private void btnLichDan_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FIOPage());
        private void btnOfDok_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OffDocPage(targetStudentId));
        private void btnVneDeya_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new VneDeyaPage(targetStudentId));
        private void btnYchDos_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new YchAchPage(targetStudentId));
    }
}