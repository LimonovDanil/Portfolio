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
using Portfolio.Functions;

namespace Portfolio.Pages
{
    /// <summary>
    /// Логика взаимодействия для CommentsWindow.xaml
    /// </summary>
    public partial class CommentsWindow : Window
    {
        private string targetType;
        private int targetId;

        public CommentsWindow(string targetType, int targetId)
        {
            InitializeComponent();
            this.targetType = targetType;
            this.targetId = targetId;
            LoadComments();
        }

        private void LoadComments()
        {
            var comments = DBClass.connect.Commentaries
                .Where(c => c.TargetType == targetType && c.TargetID == targetId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
            lbComments.ItemsSource = comments;
        }

        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNewComment.Text))
                return;

            var comment = new Commentaries
            {
                UserID = Session.CurrentUser.UserID,
                TargetType = targetType,
                TargetID = targetId,
                CommentText = tbNewComment.Text,
                CreatedAt = DateTime.Now
            };
            DBClass.connect.Commentaries.Add(comment);
            DBClass.connect.SaveChanges();
            tbNewComment.Clear();
            LoadComments();
        }
    }
}