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
    /// Логика взаимодействия для AchievementEditWindow.xaml
    /// </summary>
    public partial class AchievementEditWindow : Window
    {
        private int studentId;
        private int? achievementId;
        public int AchievementId { get; private set; }
        public string AchievementTitle { get; private set; }

        public AchievementEditWindow(int studentId, int? id = null)
        {
            InitializeComponent();
            this.studentId = studentId;
            this.achievementId = id;
            if (id.HasValue) LoadAchievement(id.Value);
        }

        private void LoadAchievement(int id)
        {
            var ach = DBClass.connect.YchebnieDostizenia.Find(id);
            if (ach == null) return;
            cmbType.SelectedItem = cmbType.Items.OfType<ComboBoxItem>().FirstOrDefault(c => c.Content.ToString() == ach.TypeName);
            tbTitle.Text = ach.Title;
            tbDescription.Text = ach.Description;
            dpDate.SelectedDate = ach.DateReceived;
            tbFilePath.Text = ach.FilePath;
            cbIsVerified.IsChecked = ach.IsVerified;
        }

        private void BrowseFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Image files (*.jpg;*.png)|*.jpg;*.png|All files (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                string destFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Achievements");
                if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);
                string destPath = System.IO.Path.Combine(destFolder, System.IO.Path.GetFileName(dialog.FileName));
                File.Copy(dialog.FileName, destPath, true);
                tbFilePath.Text = destPath;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbFilePath.Text))
            {
                MessageBox.Show("Название и файл обязательны");
                return;
            }

            YchebnieDostizenia ach;
            if (achievementId.HasValue)
                ach = DBClass.connect.YchebnieDostizenia.Find(achievementId.Value);
            else
            {
                ach = new YchebnieDostizenia { StudentID = studentId };
                DBClass.connect.YchebnieDostizenia.Add(ach);
            }

            ach.TypeName = (cmbType.SelectedItem as ComboBoxItem)?.Content.ToString();
            ach.Title = tbTitle.Text;
            ach.Description = tbDescription.Text;
            ach.DateReceived = dpDate.SelectedDate;
            ach.FilePath = tbFilePath.Text;
            ach.IsVerified = cbIsVerified.IsChecked ?? false;
            if (ach.IsVerified && !achievementId.HasValue)
            {
                ach.VerifiedBy = Session.CurrentUser?.UserID;
                ach.VerifiedDate = DateTime.Now;
            }

            DBClass.connect.SaveChanges();
            AchievementId = ach.ID;
            AchievementTitle = ach.Title;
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