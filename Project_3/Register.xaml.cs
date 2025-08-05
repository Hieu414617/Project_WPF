using Project_3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Project_3
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        public Register()
        {
            InitializeComponent();
        }

        EnglishQuizDbContext context = new EnglishQuizDbContext();

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kiểm tra input trống
                if (string.IsNullOrWhiteSpace(txtAccount.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Password) ||
                    string.IsNullOrWhiteSpace(txtConfirmPassword.Password) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text) ||
                    (rbMale.IsChecked == false && rbFemale.IsChecked == false) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra mật khẩu nhập lại có khớp không
                if (txtPassword.Password != txtConfirmPassword.Password)
                {
                    MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra định dạng email hợp lệ
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Invalid email format. Please enter a valid email.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra xem Account đã tồn tại trong database chưa
                var existingUser = context.Users.FirstOrDefault(u => u.Username == txtAccount.Text.Trim());
                if (existingUser != null)
                {
                    MessageBox.Show("This account already exists. Please use a different account.", "Duplicate Account", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tạo User để add
                User user = new User()
                {
                    FullName = txtFullName.Text,
                    Username = txtAccount.Text,
                    Password = txtPassword.Password,
                    Gender = rbMale.IsChecked == true, // Nếu Male được chọn -> true, nếu Female -> false
                    Address = txtAddress.Text,
                    Email = txtEmail.Text,
                    Role = "User"
                };

                // Thực hiện Add
                context.Users.Add(user);
                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Register successfully. Please log in to enter.");
                    //btnReset_Click(null, null);

                    Login login = new Login();
                    login.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add customer.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n" + ex.InnerException?.Message);
            }
        }

        // Hàm kiểm tra định dạng email hợp lệ
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtFullName.Text = "";
            txtAccount.Text = string.Empty;
            txtPassword.Password = string.Empty;
            txtConfirmPassword.Password = string.Empty;
            txtAddress.Text = string.Empty;

            // Bỏ chọn cả hai RadioButton
            rbMale.IsChecked = false;
            rbFemale.IsChecked = false;
            txtEmail.Text = string.Empty;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
