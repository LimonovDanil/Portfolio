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
using Portfolio.DB;
using Portfolio.Functions;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для VerifyPage.xaml
    /// </summary>
    public partial class VerifyPage : Page
    {
        public VerifyPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {

            var unverifiedYch = DBClass.connect.YchebnieDostizenia
                .Where(d => d.IsVerified == false)
                .ToList();
            dgYchDost.ItemsSource = unverifiedYch;


            var unverifiedVne = DBClass.connect.VneychebnayaDeyatelnost
                .Where(d => d.IsVerified == false)
                .ToList();
            dgVneDey.ItemsSource = unverifiedVne;
        }

        private void Verify_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int id = (int)button.Tag;
            var achievement = DBClass.connect.YchebnieDostizenia.Find(id);
            if (achievement != null)
            {
                achievement.IsVerified = true;
                achievement.VerifiedBy = Session.CurrentUser?.UserID;
                achievement.VerifiedDate = System.DateTime.Now;
                DBClass.connect.SaveChanges();

                DBClass.connect.Logs.Add(new Logs
                {
                    UserID = Session.CurrentUser?.UserID,
                    ActionType = "Верификация",
                    TargetTable = "YchebnieDostizenia",
                    TargetID = id,
                    CreatedAt = System.DateTime.Now
                });
                DBClass.connect.SaveChanges();

                LoadData();
            }
        }

        private void VerifyVne_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int id = (int)button.Tag;
            var activity = DBClass.connect.VneychebnayaDeyatelnost.Find(id);
            if (activity != null)
            {
                activity.IsVerified = true;
                DBClass.connect.SaveChanges();

                DBClass.connect.Logs.Add(new Logs
                {
                    UserID = Session.CurrentUser?.UserID,
                    ActionType = "Верификация",
                    TargetTable = "VneychebnayaDeyatelnost",
                    TargetID = id,
                    CreatedAt = System.DateTime.Now
                });
                DBClass.connect.SaveChanges();

                LoadData();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
