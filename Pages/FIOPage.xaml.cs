using Portfolio.DB;
using Portfolio.Functions;
using Portfolio.Pages;
using Portfolio.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для FIOPage.xaml
    /// </summary>
    public partial class FIOPage : Page
    {
        private List<LichnayaInfo> allStudents;
        private bool isAdminOrTeacher;
        private int? currentStudentId; 

        public FIOPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            isAdminOrTeacher = Session.HasRole("Admin") || Session.HasRole("Teacher");
            var currentUser = Session.CurrentUser;

            if (!isAdminOrTeacher)
            {
                var student = DBClass.connect.LichnayaInfo.FirstOrDefault(s => s.UserID == currentUser.UserID);
                if (student != null)
                {
                    currentStudentId = student.ID;
                    allStudents = new List<LichnayaInfo> { student };
                }
                else
                {
                    allStudents = new List<LichnayaInfo>();
                    MessageBox.Show("Ваша учётная запись не привязана к студенту. Обратитесь к администратору.");
                }
                btnAdd.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
            }
            else
            {
                allStudents = DBClass.connect.LichnayaInfo.ToList();
                btnAdd.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }

            LoadFilters();
            ApplyFilters(null, null);
            dgStudents.ItemsSource = allStudents;
        }

        private void LoadFilters()
        {
            var groups = allStudents.Select(s => s.Gryppa).Distinct().OrderBy(g => g).ToList();
            groups.Insert(0, "Все");
            cmbGroupFilter.ItemsSource = groups;
            cmbGroupFilter.SelectedIndex = 0;

            var courses = allStudents.Select(s => s.Kyrs).Distinct().OrderBy(c => c).ToList();
            courses.Insert(0, 0);
            cmbCourseFilter.ItemsSource = courses;
            cmbCourseFilter.SelectedIndex = 0;
        }

        private void ApplyFilters(object sender, RoutedEventArgs e)
        {
            var query = allStudents.AsQueryable();

            string search = tbSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.Familia.Contains(search));

            string selectedGroup = cmbGroupFilter.SelectedItem as string;
            if (selectedGroup != null && selectedGroup != "Все")
                query = query.Where(s => s.Gryppa == selectedGroup);

            if (cmbCourseFilter.SelectedItem is int selectedCourse && selectedCourse > 0)
                query = query.Where(s => s.Kyrs == selectedCourse);

            dgStudents.ItemsSource = query.ToList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdminOrTeacher) return;
            var window = new StudentEditWindow();
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Add", "LichnayaInfo", window.StudentID,
                    $"Добавлен студент {window.StudentFamilia} {window.StudentImya}");
                LoadData();
            }
        }

        private void EditStudent_Click(object sender, RoutedEventArgs e)
        {
            LichnayaInfo selected = null;
            if (isAdminOrTeacher)
            {
                selected = dgStudents.SelectedItem as LichnayaInfo;
                if (selected == null)
                {
                    MessageBox.Show("Выберите студента для редактирования");
                    return;
                }
            }
            else
            {
                selected = allStudents.FirstOrDefault();
                if (selected == null)
                {
                    MessageBox.Show("Ваши данные не найдены");
                    return;
                }
            }

            var window = new StudentEditWindow(selected.ID);
            if (window.ShowDialog() == true)
            {
                LogHelper.Log(Session.CurrentUser?.UserID, "Edit", "LichnayaInfo", selected.ID,
                    $"Изменены данные студента {selected.Familia} {selected.Imya}");
                LoadData();
            }
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdminOrTeacher) return;
            var selected = dgStudents.SelectedItem as LichnayaInfo;
            if (selected == null)
            {
                MessageBox.Show("Выберите студента для удаления");
                return;
            }

            if (MessageBox.Show($"Удалить студента {selected.Familia} {selected.Imya}? Все связанные данные будут удалены.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    int id = selected.ID;
                    int userId = selected.UserID;
                    string name = $"{selected.Familia} {selected.Imya}";

                    DBClass.connect.YchebnieMateriali.RemoveRange(DBClass.connect.YchebnieMateriali.Where(g => g.StudentID == id));
                    DBClass.connect.YchebnieDostizenia.RemoveRange(DBClass.connect.YchebnieDostizenia.Where(a => a.StudentID == id));
                    DBClass.connect.VneychebnayaDeyatelnost.RemoveRange(DBClass.connect.VneychebnayaDeyatelnost.Where(a => a.StudentID == id));
                    DBClass.connect.OficialnyeDocumenti.RemoveRange(DBClass.connect.OficialnyeDocumenti.Where(d => d.StudentID == id));
                    DBClass.connect.Commentaries.RemoveRange(DBClass.connect.Commentaries.Where(c => c.TargetType == "LichnayaInfo" && c.TargetID == id));
                    DBClass.connect.SaveChanges();

                    DBClass.connect.LichnayaInfo.Remove(selected);
                    DBClass.connect.SaveChanges();

                    var user = DBClass.connect.Users.FirstOrDefault(u => u.UserID == userId);
                    if (user != null)
                    {
                        DBClass.connect.Logs.RemoveRange(DBClass.connect.Logs.Where(l => l.UserID == userId));
                        DBClass.connect.UserRoles.RemoveRange(DBClass.connect.UserRoles.Where(ur => ur.UserID == userId));
                        DBClass.connect.Users.Remove(user);
                        DBClass.connect.SaveChanges();
                    }

                    LogHelper.Log(Session.CurrentUser?.UserID, "Delete", "LichnayaInfo", id, $"Удалён студент {name}");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }

        private void NavigateToPage<T>(Func<int, T> pageConstructor) where T : Page
        {
            int selectedId;
            if (isAdminOrTeacher)
            {
                var selected = dgStudents.SelectedItem as LichnayaInfo;
                if (selected == null)
                {
                    MessageBox.Show("Выберите студента");
                    return;
                }
                selectedId = selected.ID;
            }
            else
            {
                selectedId = currentStudentId ?? 0;
                if (selectedId == 0)
                {
                    MessageBox.Show("Ваши данные не найдены");
                    return;
                }
            }
            NavigationService.Navigate(pageConstructor(selectedId));
        }

        private void btnOfDok_Click(object sender, RoutedEventArgs e) => NavigateToPage(id => new OffDocPage(id));
        private void btnVneDeya_Click(object sender, RoutedEventArgs e) => NavigateToPage(id => new VneDeyaPage(id));
        private void btnYchDos_Click(object sender, RoutedEventArgs e) => NavigateToPage(id => new YchAchPage(id));
        private void btnYchMat_Click(object sender, RoutedEventArgs e) => NavigateToPage(id => new YchMatPage(id));
        private void PrintPortfolio_Click(object sender, RoutedEventArgs e) => NavigateToPage(id => new PrintPortfolioPage(id));
    }
}