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
using Portfolio.DB;
using System.IO;

namespace Portfolio.Windows
{
    /// <summary>
    /// Логика взаимодействия для DocumentEditWindow.xaml
    /// </summary>
    public partial class DocumentEditWindow : Window
    {
        private int studentId;
        private int? docId;
        public int DocumentId { get; private set; }
        public string DocumentTitle { get; private set; }

        public DocumentEditWindow(int studentId, int? id = null)
        {
            InitializeComponent();
            this.studentId = studentId;
            this.docId = id;
            if (id.HasValue)
                LoadDocument(id.Value);
        }

        private void LoadDocument(int id)
        {
            var doc = DBClass.connect.OficialnyeDocumenti.Find(id);
            if (doc == null) return;

            var docType = cmbDocType.Items.OfType<ComboBoxItem>().FirstOrDefault(c => c.Content.ToString() == doc.DocType);
            if (docType != null) cmbDocType.SelectedItem = docType;

            tbTitle.Text = doc.Title;
            dpIssueDate.SelectedDate = doc.IssueDate;
            dpExpiryDate.SelectedDate = doc.ExpiryDate;
            tbFilePath.Text = doc.FilePath;
            cbIsVerified.IsChecked = doc.IsVerified;
        }

        private void BrowseFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Все файлы (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                string destFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
                if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);
                string destPath = System.IO.Path.Combine(destFolder, System.IO.Path.GetFileName(dialog.FileName));
                try
                {
                    File.Copy(dialog.FileName, destPath, true);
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
            if (string.IsNullOrWhiteSpace(tbTitle.Text))
            {
                MessageBox.Show("Введите название документа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(tbFilePath.Text))
            {
                MessageBox.Show("Выберите файл документа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OficialnyeDocumenti doc;
            if (docId.HasValue)
            {
                doc = DBClass.connect.OficialnyeDocumenti.Find(docId.Value);
                if (doc == null)
                {
                    MessageBox.Show("Документ не найден");
                    return;
                }
            }
            else
            {
                doc = new OficialnyeDocumenti { StudentID = studentId };
                DBClass.connect.OficialnyeDocumenti.Add(doc);
            }

            doc.DocType = (cmbDocType.SelectedItem as ComboBoxItem)?.Content.ToString();
            doc.Title = tbTitle.Text;
            doc.IssueDate = dpIssueDate.SelectedDate;
            doc.ExpiryDate = dpExpiryDate.SelectedDate;
            doc.FilePath = tbFilePath.Text;
            doc.IsVerified = cbIsVerified.IsChecked ?? false;

            DBClass.connect.SaveChanges();

            DocumentId = doc.ID;
            DocumentTitle = doc.Title;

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