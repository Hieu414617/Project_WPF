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

namespace Project_3
{
    /// <summary>
    /// Interaction logic for UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        private int _userId;

        public UserWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Login loginWindow = new Login();
                loginWindow.Show();

                Window currentWindow = Window.GetWindow(this);
                if (currentWindow != null)
                {
                    currentWindow.Close();
                }
            }
        }

        private void btnTest_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ListofExams(_userId);
        }

        private void btnResult_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ResultsInformation(_userId);
        }

        private void btnUserInformation_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new UserInformation(_userId);
        }
    }
}
