using Project_3.Models;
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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        EnglishQuizDbContext context = new EnglishQuizDbContext();

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = context.Users
                    .FirstOrDefault(u => u.Username == txtAccount.Text && u.Password == txtPassword.Password);

                if (user != null)
                {
                    MessageBox.Show("Login successfully");

                    if (user.Role == "Admin")
                    {
                        AdminWindow adminWindow = new AdminWindow();
                        adminWindow.Show();
                    }
                    else if (user.Role == "User")
                    {
                        UserWindow userWindow = new UserWindow(user.UserId);
                        userWindow.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid role");
                        return;
                    }

                    this.Close(); // Đóng cửa sổ Login sau khi đăng nhập thành công
                }
                else
                {
                    MessageBox.Show("Login failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtAccount.Text = "";
            txtPassword.Password = "";
        }

        private void btnForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            ForgotPassword forgotPassword = new ForgotPassword();
            forgotPassword.Show();
            this.Close();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
