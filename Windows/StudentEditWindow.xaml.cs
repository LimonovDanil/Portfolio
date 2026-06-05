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
using System.IO;
using Portfolio.DB;
using Portfolio.Functions;

namespace Portfolio.Windows
{
    /// <summary>
    /// Логика взаимодействия для StudentEditWindow.xaml
    /// </summary>
    public partial class StudentEditWindow : Window
    {
        private int? studentId;
        private LichnayaInfo student;
        private bool isAdminOrTeacher;

        public int StudentID { get; private set; }
        public string StudentFamilia { get; private set; }
        public string StudentImya { get; private set; }

        public StudentEditWindow(int? id = null)
        {
            InitializeComponent();
            studentId = id;
            isAdminOrTeacher = Session.HasRole("Admin") || Session.HasRole("Teacher");

            if (id.HasValue)
                LoadStudent(id.Value);
            else
                ApplyPermissionsForNew(); 
            if (!isAdminOrTeacher && id.HasValue)
            {
                tbFamilia.IsEnabled = false;
                tbImya.IsEnabled = false;
                tbOtchestvo.IsEnabled = false;
                tbNapravlenie.IsEnabled = false;
                cmbForma.IsEnabled = false;
                tbGryppa.IsEnabled = false;
                cmbKyrs.IsEnabled = false;
                cmbBudget.IsEnabled = false;
            }
        }

        private void LoadStudent(int id)
        {
            student = DBClass.connect.LichnayaInfo.Find(id);
            if (student == null) return;

            if (!isAdminOrTeacher && student.UserID != Session.CurrentUser.UserID)
            {
                MessageBox.Show("Вы не можете редактировать данные другого студента.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
                return;
            }

            tbFamilia.Text = student.Familia;
            tbImya.Text = student.Imya;
            tbOtchestvo.Text = student.Otchestvo;
            tbNapravlenie.Text = student.NapravlenieSpecialnosti;

            var forma = cmbForma.Items.OfType<ComboBoxItem>().FirstOrDefault(c => c.Content.ToString() == student.FormaObychenia);
            if (forma != null) cmbForma.SelectedItem = forma;

            tbGryppa.Text = student.Gryppa;
            var kurs = cmbKyrs.Items.OfType<ComboBoxItem>().FirstOrDefault(c => c.Content.ToString() == student.Kyrs.ToString());
            if (kurs != null) cmbKyrs.SelectedItem = kurs;

            var budget = cmbBudget.Items.OfType<ComboBoxItem>().FirstOrDefault(c => c.Content.ToString() == student.BydjetKommerciya);
            if (budget != null) cmbBudget.SelectedItem = budget;

            tbPhone.Text = student.Phone;
            tbEmail.Text = student.Email;
            tbFotoPath.Text = student.FotoPath;
        }

        private void ApplyPermissionsForNew()
        {
            if (!isAdminOrTeacher)
            {
                MessageBox.Show("У вас нет прав на добавление нового студента.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
                return;
            }
        }

        private void BrowsePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Изображения (*.jpg;*.png;*.jpeg;*.bmp)|*.jpg;*.png;*.jpeg;*.bmp|Все файлы (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                string destFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);
                string destPath = System.IO.Path.Combine(destFolder, System.IO.Path.GetFileName(dialog.FileName));
                try
                {
                    File.Copy(dialog.FileName, destPath, true);
                    tbFotoPath.Text = destPath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка копирования файла: {ex.Message}");
                }
            }
        }

        private void ClearPhoto_Click(object sender, RoutedEventArgs e)
        {
            tbFotoPath.Text = "";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFamilia.Text) || string.IsNullOrWhiteSpace(tbImya.Text))
            {
                MessageBox.Show("Фамилия и имя обязательны для заполнения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LichnayaInfo targetStudent;
            bool isNew = false;

            if (studentId.HasValue)
            {
                targetStudent = DBClass.connect.LichnayaInfo.Find(studentId.Value);
                if (targetStudent == null)
                {
                    MessageBox.Show("Студент не найден");
                    return;
                }
                if (!isAdminOrTeacher && targetStudent.UserID != Session.CurrentUser.UserID)
                {
                    MessageBox.Show("Вы не можете редактировать данные другого студента.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                if (!isAdminOrTeacher)
                {
                    MessageBox.Show("У вас нет прав на создание нового студента.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                targetStudent = new LichnayaInfo();
                var newUser = new Users
                {
                    Login = (tbFamilia.Text + tbImya.Text).ToLower() + DateTime.Now.Ticks.ToString(),
                    PasswordHash = "temp_hash", 
                    Salt = "temp_salt",
                    Email = tbEmail.Text,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.Users.Add(newUser);
                DBClass.connect.SaveChanges();
                targetStudent.UserID = newUser.UserID;
                DBClass.connect.LichnayaInfo.Add(targetStudent);
                isNew = true;
            }
            targetStudent.Familia = tbFamilia.Text;
            targetStudent.Imya = tbImya.Text;
            targetStudent.Otchestvo = tbOtchestvo.Text;
            targetStudent.Phone = tbPhone.Text;
            targetStudent.Email = tbEmail.Text;
            targetStudent.FotoPath = tbFotoPath.Text;

            if (isAdminOrTeacher || isNew)
            {
                targetStudent.NapravlenieSpecialnosti = tbNapravlenie.Text;
                targetStudent.FormaObychenia = (cmbForma.SelectedItem as ComboBoxItem)?.Content.ToString();
                targetStudent.Gryppa = tbGryppa.Text;
                if (int.TryParse((cmbKyrs.SelectedItem as ComboBoxItem)?.Content.ToString(), out int kurs))
                    targetStudent.Kyrs = kurs;
                targetStudent.BydjetKommerciya = (cmbBudget.SelectedItem as ComboBoxItem)?.Content.ToString();
            }

            DBClass.connect.SaveChanges();

            StudentID = targetStudent.ID;
            StudentFamilia = targetStudent.Familia;
            StudentImya = targetStudent.Imya;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}