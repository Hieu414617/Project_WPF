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

namespace Project_3
{
    /// <summary>
    /// Interaction logic for UserInformation.xaml
    /// </summary>
    public partial class UserInformation : UserControl
    {
        private int _userId;
        private EnglishQuizDbContext context = new EnglishQuizDbContext();

        public UserInformation(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Gọi hàm load dữ liệu
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            var user = context.Users.FirstOrDefault(u => u.UserId == _userId);
            if (user != null)
            {
                txtUserId.Text = user.UserId.ToString();
                txtFullName.Text = user.FullName;
                txtUserName.Text = user.Username;
                txtPassword.Text = user.Password;
                txtAddress.Text = user.Address;

                // Kiểm tra và chọn RadioButton
                if (user.Gender)
                {
                    rbMale.IsChecked = true;
                }
                else
                {
                    rbFemale.IsChecked = true;
                }

                txtEmail.Text = user.Email;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                (rbMale.IsChecked == false && rbFemale.IsChecked == false) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("All fields must be filled!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra định dạng email hợp lệ
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Invalid email format. Please enter a valid email.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = context.Users.FirstOrDefault(u => u.UserId == _userId);
            if (user != null)
            {
                if (context.Users.Any(c => c.Username == txtUserName.Text.Trim() && c.UserId != Convert.ToInt32(txtUserId.Text)))
                {
                    MessageBox.Show("Username already exists. Please choose another name.");
                    return;
                }

                user.FullName = txtFullName.Text;
                user.Username = txtUserName.Text;
                user.Password = txtPassword.Text;
                user.Address = txtAddress.Text;
                user.Gender = rbMale.IsChecked == true;
                user.Email = txtEmail.Text;

                try
                {
                    context.SaveChanges();
                    MessageBox.Show("User information updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating user: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Hàm kiểm tra định dạng email hợp lệ
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

    }
}
