using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.Win32;
using Portfolio.DB;
using Portfolio.Functions;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Paragraph = iText.Layout.Element.Paragraph;
using Table = iText.Layout.Element.Table;
using TextAlignment = iText.Layout.Properties.TextAlignment;
using PdfImage = iText.Layout.Element.Image;


namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для PrintPortfolioPage.xaml
    /// </summary>
    public partial class PrintPortfolioPage : Page
    {
        private int studentId;
        private LichnayaInfo student;
        private System.Collections.Generic.List<YchebnieMateriali> ychebMateriali;
        private System.Collections.Generic.List<YchebnieDostizenia> ychebDostizenia;
        private System.Collections.Generic.List<VneychebnayaDeyatelnost> vneDeyatelnost;
        private System.Collections.Generic.List<OficialnyeDocumenti> oficialDocs;

        public PrintPortfolioPage(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
            LoadData();
            BuildPreview();
        }

        private void LoadData()
        {
            student = DBClass.connect.LichnayaInfo.FirstOrDefault(s => s.ID == studentId);
            if (student == null) return;

            ychebMateriali = DBClass.connect.YchebnieMateriali
                .Where(g => g.StudentID == studentId)
                .OrderBy(g => g.Semester)
                .ThenBy(g => g.DisciplineName)
                .ToList();

            ychebDostizenia = DBClass.connect.YchebnieDostizenia
                .Where(a => a.StudentID == studentId)
                .OrderByDescending(a => a.DateReceived)
                .ToList();

            vneDeyatelnost = DBClass.connect.VneychebnayaDeyatelnost
                .Where(a => a.StudentID == studentId)
                .OrderByDescending(a => a.DateEvent)
                .ToList();

            oficialDocs = DBClass.connect.OficialnyeDocumenti
                .Where(d => d.StudentID == studentId)
                .OrderBy(d => d.IssueDate)
                .ToList();
        }

        private void BuildPreview()
        {
            spPreview.Children.Clear();
            if (student == null)
            {
                spPreview.Children.Add(new TextBlock { Text = "Студент не найден", Foreground = Brushes.Red });
                return;
            }

            var headerBorder = new Border
            {
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 15),
                Padding = new Thickness(10),
                CornerRadius = new CornerRadius(5)
            };
            var headerStack = new StackPanel { Orientation = Orientation.Horizontal };
            if (!string.IsNullOrEmpty(student.FotoPath) && File.Exists(student.FotoPath))
            {
                try
                {

                    var img = new System.Windows.Controls.Image
                    {
                        Source = new BitmapImage(new Uri(student.FotoPath, UriKind.RelativeOrAbsolute)),
                        Width = 100,
                        Height = 100,
                        Margin = new Thickness(0, 0, 20, 0),
                        Stretch = Stretch.UniformToFill
                    };
                    headerStack.Children.Add(img);
                }
                catch { }
            }
            var infoStack = new StackPanel();
            infoStack.Children.Add(new TextBlock
            {
                Text = $"{student.Familia} {student.Imya} {student.Otchestvo}",
                FontSize = 18,
                FontWeight = System.Windows.FontWeights.Bold
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = $"Направление: {student.NapravlenieSpecialnosti} | Группа: {student.Gryppa}, курс {student.Kyrs}"
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = $"Форма обучения: {student.FormaObychenia}, {student.BydjetKommerciya}"
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = $"Телефон: {student.Phone} | Email: {student.Email}"
            });
            headerStack.Children.Add(infoStack);
            headerBorder.Child = headerStack;
            spPreview.Children.Add(headerBorder);

            if (ychebMateriali.Any())
            {
                spPreview.Children.Add(new TextBlock
                {
                    Text = "Успеваемость",
                    FontSize = 16,
                    FontWeight = System.Windows.FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 5)
                });
                var grid = new DataGrid
                {
                    ItemsSource = ychebMateriali,
                    AutoGenerateColumns = false,
                    IsReadOnly = true,
                    MaxHeight = 300,
                    Margin = new Thickness(0, 0, 0, 10)
                };
                grid.Columns.Add(new DataGridTextColumn { Header = "Семестр", Binding = new System.Windows.Data.Binding("Semester") });
                grid.Columns.Add(new DataGridTextColumn { Header = "Дисциплина", Binding = new System.Windows.Data.Binding("DisciplineName") });
                grid.Columns.Add(new DataGridTextColumn { Header = "Оценка", Binding = new System.Windows.Data.Binding("Grade") });
                grid.Columns.Add(new DataGridTextColumn { Header = "Преподаватель", Binding = new System.Windows.Data.Binding("TeacherName") });
                spPreview.Children.Add(grid);
            }

            if (ychebDostizenia.Any())
            {
                spPreview.Children.Add(new TextBlock
                {
                    Text = "Учебные достижения",
                    FontSize = 16,
                    FontWeight = System.Windows.FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 5)
                });
                foreach (var ach in ychebDostizenia)
                {
                    var tb = new TextBlock
                    {
                        Text = $"• {ach.TypeName}: {ach.Title} ({ach.DateReceived:dd.MM.yyyy}) – {(ach.IsVerified ? "Подтверждено" : "Не подтверждено")}",
                        Margin = new Thickness(0, 2, 0, 2),
                        TextWrapping = TextWrapping.Wrap
                    };
                    spPreview.Children.Add(tb);
                    if (!string.IsNullOrEmpty(ach.Description))
                    {
                        spPreview.Children.Add(new TextBlock
                        {
                            Text = $"   {ach.Description}",
                            Foreground = Brushes.Gray,
                            FontSize = 11,
                            Margin = new Thickness(15, 0, 0, 5)
                        });
                    }
                }
            }

            if (vneDeyatelnost.Any())
            {
                spPreview.Children.Add(new TextBlock
                {
                    Text = "Внеучебная деятельность",
                    FontSize = 16,
                    FontWeight = System.Windows.FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 5)
                });
                foreach (var act in vneDeyatelnost)
                {
                    spPreview.Children.Add(new TextBlock
                    {
                        Text = $"• {act.TypeName}: {act.Title} ({act.DateEvent:dd.MM.yyyy}) – {(act.IsVerified ? "Подтверждено" : "Не подтверждено")}",
                        Margin = new Thickness(0, 2, 0, 2),
                        TextWrapping = TextWrapping.Wrap
                    });
                }
            }

            if (oficialDocs.Any())
            {
                spPreview.Children.Add(new TextBlock
                {
                    Text = "Официальные документы",
                    FontSize = 16,
                    FontWeight = System.Windows.FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 5)
                });
                var docGrid = new DataGrid
                {
                    ItemsSource = oficialDocs,
                    AutoGenerateColumns = false,
                    IsReadOnly = true,
                    MaxHeight = 200,
                    Margin = new Thickness(0, 0, 0, 10)
                };
                var dateBinding = new System.Windows.Data.Binding("IssueDate");
                dateBinding.StringFormat = "dd.MM.yyyy";
                docGrid.Columns.Add(new DataGridTextColumn { Header = "Тип", Binding = new System.Windows.Data.Binding("DocType") });
                docGrid.Columns.Add(new DataGridTextColumn { Header = "Название", Binding = new System.Windows.Data.Binding("Title") });
                docGrid.Columns.Add(new DataGridTextColumn { Header = "Дата выдачи", Binding = dateBinding });
                docGrid.Columns.Add(new DataGridCheckBoxColumn { Header = "Подтверждён", Binding = new System.Windows.Data.Binding("IsVerified") });
                spPreview.Children.Add(docGrid);
            }
        }

        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (student == null) return;

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "PDF файлы (*.pdf)|*.pdf",
                FileName = $"Portfolio_{student.Familia}_{student.Imya}_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    GeneratePdf(saveDialog.FileName);
                    tbStatus.Text = $"PDF сохранён: {saveDialog.FileName}";
                    tbStatus.Foreground = Brushes.Green;
                }
                catch (Exception ex)
                {
                    tbStatus.Text = $"Ошибка: {ex.Message}";
                    tbStatus.Foreground = Brushes.Red;
                }
            }
        }

        private void GeneratePdf(string filePath)
        {
            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            {
                var document = new Document(pdf);
                document.SetMargins(30, 30, 30, 30);

                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
                PdfFont normalFont = PdfFontFactory.CreateFont(StandardFonts.TIMES_ROMAN);

                Paragraph title = new Paragraph($"Портфолио студента: {student.Familia} {student.Imya} {student.Otchestvo}")
                    .SetFontSize(18).SetFont(boldFont).SetTextAlignment(TextAlignment.CENTER);
                document.Add(title);

                document.Add(new Paragraph($"Направление: {student.NapravlenieSpecialnosti} | Группа: {student.Gryppa}, курс {student.Kyrs}").SetFont(normalFont));
                document.Add(new Paragraph($"Форма обучения: {student.FormaObychenia}, {student.BydjetKommerciya}").SetFont(normalFont));
                document.Add(new Paragraph($"Телефон: {student.Phone} | Email: {student.Email}").SetFont(normalFont));
                document.Add(new Paragraph(" "));

                if (!string.IsNullOrEmpty(student.FotoPath) && File.Exists(student.FotoPath))
                {
                    try
                    {
                        var imgData = iText.IO.Image.ImageDataFactory.Create(student.FotoPath);
                        var img = new PdfImage(imgData).SetWidth(100).SetHeight(100);
                        document.Add(img);
                    }
                    catch { }
                }

                if (ychebMateriali.Any())
                {
                    document.Add(new Paragraph("Успеваемость").SetFont(boldFont).SetFontSize(14));
                    var table = new Table(4).UseAllAvailableWidth();
                    table.AddHeaderCell("Семестр");
                    table.AddHeaderCell("Дисциплина");
                    table.AddHeaderCell("Оценка");
                    table.AddHeaderCell("Преподаватель");
                    foreach (var g in ychebMateriali)
                    {
                        table.AddCell(g.Semester.ToString());
                        table.AddCell(g.DisciplineName);
                        table.AddCell(g.Grade.ToString());
                        table.AddCell(g.TeacherName ?? "");
                    }
                    document.Add(table);
                }

                if (ychebDostizenia.Any())
                {
                    document.Add(new Paragraph("Учебные достижения").SetFont(boldFont).SetFontSize(14));
                    foreach (var a in ychebDostizenia)
                    {
                        document.Add(new Paragraph($"• {a.TypeName}: {a.Title} ({a.DateReceived:dd.MM.yyyy}) – {(a.IsVerified ? "Подтверждено" : "Не подтверждено")}").SetFont(normalFont));
                        if (!string.IsNullOrEmpty(a.Description))
                            document.Add(new Paragraph($"   {a.Description}").SetFontSize(10).SetFont(normalFont));
                    }
                }

                if (vneDeyatelnost.Any())
                {
                    document.Add(new Paragraph("Внеучебная деятельность").SetFont(boldFont).SetFontSize(14));
                    foreach (var a in vneDeyatelnost)
                    {
                        document.Add(new Paragraph($"• {a.TypeName}: {a.Title} ({a.DateEvent:dd.MM.yyyy}) – {(a.IsVerified ? "Подтверждено" : "Не подтверждено")}").SetFont(normalFont));
                    }
                }

                if (oficialDocs.Any())
                {
                    document.Add(new Paragraph("Официальные документы").SetFont(boldFont).SetFontSize(14));
                    var docTable = new Table(4).UseAllAvailableWidth();
                    docTable.AddHeaderCell("Тип");
                    docTable.AddHeaderCell("Название");
                    docTable.AddHeaderCell("Дата выдачи");
                    docTable.AddHeaderCell("Подтверждён");
                    foreach (var d in oficialDocs)
                    {
                        docTable.AddCell(d.DocType);
                        docTable.AddCell(d.Title);
                        docTable.AddCell(d.IssueDate?.ToString("dd.MM.yyyy") ?? "");
                        docTable.AddCell(d.IsVerified ? "Да" : "Нет");
                    }
                    document.Add(docTable);
                }

                document.Close();
            }
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                try
                {
                    FixedDocument fixedDoc = new FixedDocument();
                    PageContent pageContent = new PageContent();
                    FixedPage fixedPage = new FixedPage();

                    var visual = spPreview;
                    FixedPage.SetLeft(visual, 0);
                    FixedPage.SetTop(visual, 0);
                    visual.Width = printDialog.PrintableAreaWidth;
                    visual.Height = printDialog.PrintableAreaHeight;
                    fixedPage.Children.Add(visual);
                    pageContent.Child = fixedPage;
                    fixedDoc.Pages.Add(pageContent);
                    printDialog.PrintDocument(fixedDoc.DocumentPaginator, $"Портфолио {student.Familia} {student.Imya}");
                    tbStatus.Text = "Документ отправлен на печать";
                    tbStatus.Foreground = Brushes.Green;
                }
                catch (Exception ex)
                {
                    tbStatus.Text = $"Ошибка печати: {ex.Message}";
                    tbStatus.Foreground = Brushes.Red;
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}