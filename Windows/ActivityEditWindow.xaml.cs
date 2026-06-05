using Portfolio.DB;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace Portfolio.Windows
{
    /// <summary>
    /// Логика взаимодействия для ActivityEditWindow.xaml
    /// </summary>
    public partial class ActivityEditWindow : Window
    {
        private int studentId;
        private int? activityId;
        public int ActivityId { get; private set; }
        public string ActivityTitle { get; private set; }

        public ActivityEditWindow(int studentId, int? id = null)
        {
            InitializeComponent();
            this.studentId = studentId;
            this.activityId = id;
            if (id.HasValue) LoadActivity(id.Value);
        }

        private void LoadActivity(int id)
        {
            var act = DBClass.connect.VneychebnayaDeyatelnost.Find(id);
            if (act == null) return;
            cmbType.SelectedItem = cmbType.Items.OfType<ComboBoxItem>().FirstOrDefault(c => c.Content.ToString() == act.TypeName);
            tbTitle.Text = act.Title;
            tbDescription.Text = act.Description;
            dpDate.SelectedDate = act.DateEvent;
            tbFilePath.Text = act.FilePath;
            cbIsVerified.IsChecked = act.IsVerified;
        }

        private void BrowseFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Изображения (*.jpg;*.png)|*.jpg;*.png|Все файлы (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                string destFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Activities");
                if (!System.IO.Directory.Exists(destFolder)) System.IO.Directory.CreateDirectory(destFolder);
                string destPath = System.IO.Path.Combine(destFolder, System.IO.Path.GetFileName(dialog.FileName));
                try
                {
                    System.IO.File.Copy(dialog.FileName, destPath, true);
                    tbFilePath.Text = destPath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка копирования файла: {ex.Message}");
                }
            }
        }

        private void ClearFile_Click(object sender, RoutedEventArgs e)
        {
            tbFilePath.Text = "";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbFilePath.Text))
            {
                MessageBox.Show("Название и файл обязательны");
                return;
            }

            VneychebnayaDeyatelnost act;
            if (activityId.HasValue)
                act = DBClass.connect.VneychebnayaDeyatelnost.Find(activityId.Value);
            else
            {
                act = new VneychebnayaDeyatelnost { StudentID = studentId };
                DBClass.connect.VneychebnayaDeyatelnost.Add(act);
            }

            act.TypeName = (cmbType.SelectedItem as ComboBoxItem)?.Content.ToString();
            act.Title = tbTitle.Text;
            act.Description = tbDescription.Text;
            act.DateEvent = dpDate.SelectedDate;
            act.FilePath = tbFilePath.Text;
            if (!activityId.HasValue)
                act.IsVerified = false;

            DBClass.connect.SaveChanges();
            ActivityId = act.ID;
            ActivityTitle = act.Title;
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
