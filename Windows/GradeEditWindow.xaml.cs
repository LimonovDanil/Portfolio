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

namespace Portfolio.Windows
{
    /// <summary>
    /// Логика взаимодействия для GradeEditWindow.xaml
    /// </summary>
    public partial class GradeEditWindow : Window
    {
        private int studentId;
        private int? gradeId;
        public int GradeId { get; private set; }
        public string DisciplineName { get; private set; }

        public GradeEditWindow(int studentId, int? id = null)
        {
            InitializeComponent();
            this.studentId = studentId;
            this.gradeId = id;
            if (id.HasValue) LoadGrade(id.Value);
            else
            {

                cmbSemester.SelectedIndex = 0;
                cmbGrade.SelectedIndex = 2; 
            }
        }

        private void LoadGrade(int id)
        {
            var grade = DBClass.connect.YchebnieMateriali.Find(id);
            if (grade == null) return;

            cmbSemester.SelectedItem = cmbSemester.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(c => c.Content.ToString() == grade.Semester.ToString());
            tbDiscipline.Text = grade.DisciplineName;
            cmbGrade.SelectedItem = cmbGrade.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(c => c.Content.ToString() == grade.Grade.ToString());
            tbTeacher.Text = grade.TeacherName;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDiscipline.Text))
            {
                MessageBox.Show("Введите название дисциплины", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedSemester = cmbSemester.SelectedItem as ComboBoxItem;
            if (selectedSemester == null)
            {
                MessageBox.Show("Выберите семестр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int semester = int.Parse(selectedSemester.Content.ToString());

            var selectedGrade = cmbGrade.SelectedItem as ComboBoxItem;
            if (selectedGrade == null)
            {
                MessageBox.Show("Выберите оценку", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            decimal gradeValue = decimal.Parse(selectedGrade.Content.ToString());

            YchebnieMateriali grade;
            if (gradeId.HasValue)
            {
                grade = DBClass.connect.YchebnieMateriali.Find(gradeId.Value);
                if (grade == null)
                {
                    MessageBox.Show("Запись не найдена");
                    return;
                }
            }
            else
            {
                grade = new YchebnieMateriali { StudentID = studentId };
                DBClass.connect.YchebnieMateriali.Add(grade);
            }

            grade.Semester = semester;
            grade.DisciplineName = tbDiscipline.Text;
            grade.Grade = gradeValue;
            grade.TeacherName = tbTeacher.Text;

            DBClass.connect.SaveChanges();
            GradeId = grade.ID;
            DisciplineName = grade.DisciplineName;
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