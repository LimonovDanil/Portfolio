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
    /// Логика взаимодействия для OffDocPage.xaml
    /// </summary>
    public partial class OffDocPage : Page
    {
        private int studentId;
        private bool isAdminOrTeacher;
        private bool isMyOwn; 

        public OffDocPage(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            isAdminOrTeacher = Session.HasRole("Admin") || Session.HasRole("Teacher");
            var currentUser = Session.CurrentUser;

            if (!isAdminOrTeacher)
            {
                var myStudent = DBClass.connect.LichnayaInfo.FirstOrDefault(s => s.UserID == currentUser.UserID);
                if (myStudent == null || myStudent.ID != studentId)
                {
                    MessageBox.Show("Вы можете просматривать только свои документы.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.GoBack();
                    return;
                }
                isMyOwn = true;
            }

            if (!isAdminOrTeacher)
            {
                btnAdd.Visibility = Visibility.Visible;
                btnEdit.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }

            LoadDocs();
        }

        private void LoadDocs()
        {
            var docs = DBClass.connect.OficialnyeDocumenti
                .Where(d => d.StudentID == studentId)
                .OrderBy(d => d.IssueDate)
                .ToList();
            dgDocs.ItemsSource = docs;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadDocs();

        private void AddDoc_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdminOrTeacher && !isMyOwn) return; 
            var window = new DocumentEditWindow(studentId);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Add", "OficialnyeDocumenti", window.DocumentId,
                    $"Добавлен документ {window.DocumentTitle} для студента {studentId}");
                LoadDocs();
            }
        }

        private void EditDoc_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDocs.SelectedItem as OficialnyeDocumenti;
            if (selected == null)
            {
                MessageBox.Show("Выберите документ");
                return;
            }
            if (!isAdminOrTeacher && selected.StudentID != studentId)
            {
                MessageBox.Show("Вы можете редактировать только свои документы.");
                return;
            }
            var window = new DocumentEditWindow(studentId, selected.ID);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Edit", "OficialnyeDocumenti", selected.ID,
                    $"Изменён документ {selected.Title}");
                LoadDocs();
            }
        }

        private void DeleteDoc_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDocs.SelectedItem as OficialnyeDocumenti;
            if (selected == null)
            {
                MessageBox.Show("Выберите документ");
                return;
            }
            if (!isAdminOrTeacher && selected.StudentID != studentId)
            {
                MessageBox.Show("Вы можете удалять только свои документы.");
                return;
            }
            if (MessageBox.Show("Удалить документ?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = selected.ID;
                string title = selected.Title;
                DBClass.connect.OficialnyeDocumenti.Remove(selected);
                DBClass.connect.SaveChanges();
                LogHelper.Log(Session.CurrentUser?.UserID, "Delete", "OficialnyeDocumenti", id, $"Удалён документ {title}");
                LoadDocs();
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

        private void btnLichDan_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FIOPage());
        private void btnVneDeya_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new VneDeyaPage(studentId));
        private void btnYchDos_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new YchAchPage(studentId));
        private void btnYchMat_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new YchMatPage(studentId));

    }
}