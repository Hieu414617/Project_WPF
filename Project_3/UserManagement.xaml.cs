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
    /// Interaction logic for UserManagement.xaml
    /// </summary>
    public partial class UserManagement : UserControl
    {
        public UserManagement()
        {
            InitializeComponent();
            LoadRoles();
            LoadData();
        }

        EnglishQuizDbContext context = new EnglishQuizDbContext();

        private void LoadRoles()
        {
            cboRole.ItemsSource = new List<string> { "Admin", "User" };
        }

        private void LoadData()
        {
            try
            {
                //var data = context.Products.ToList();

                var data = context.Users.Select(p => new
                {
                    p.UserId,
                    p.FullName,
                    p.Username,
                    p.Password,
                    p.Address,
                    Gender = p.Gender ? "Male" : "Female",
                    p.Role,
                    p.Email
                }).ToList();

                dgCustomers.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgCustomers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCustomers.SelectedIndex == -1)
            {
                return;
            }

            var item = dgCustomers.SelectedItem as dynamic;
            txtUserId.Text = item.UserId.ToString();
            txtFullName.Text = item.FullName.ToString();
            txtUserName.Text = item.Username.ToString();
            txtPassword.Text = item.Password.ToString();
            txtAddress.Text = item.Address.ToString();
            if (item.Gender.ToString() == "Male")
            {
                rbMale.IsChecked = true;
                rbFemale.IsChecked = false;
            }
            else
            {
                rbMale.IsChecked = false;
                rbFemale.IsChecked = true;
            }
            cboRole.Text = item.Role;
            txtEmail.Text = item.Email.ToString();
        }

        //private void btnAdd_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        //Check input
        //        if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
        //            string.IsNullOrWhiteSpace(txtUserName.Text) ||
        //            string.IsNullOrWhiteSpace(txtPassword.Text) ||
        //            string.IsNullOrWhiteSpace(txtAddress.Text) ||
        //            (rbMale.IsChecked == false && rbFemale.IsChecked == false) ||
        //            cboRole.SelectedValue == null)
        //        {
        //            MessageBox.Show("Please fill in all fields.");
        //            return;
        //        }

        //        // Tạo Product để add
        //        User user = new User()
        //        {
        //            FullName = txtFullName.Text,
        //            Username = txtUserName.Text,
        //            Password = txtPassword.Text,
        //            Address = txtAddress.Text,
        //            Gender = rbMale.IsChecked == true,
        //            Role = cboRole.SelectedItem.ToString()
        //        };

        //        // Thực hiện Add
        //        context.Users.Add(user);
        //        if (context.SaveChanges() > 0)
        //        {
        //            MessageBox.Show("Add successfully");
        //            LoadData();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message + "\n" + ex.InnerException?.Message);
        //    }
        //}

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtUserId.Text = "";
            txtFullName.Text = "";
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtAddress.Text = "";
            rbMale.IsChecked = false;
            rbFemale.IsChecked = false;
            cboRole.SelectedValue = 0;
            txtEmail.Text = "";
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Check input
                if (String.IsNullOrEmpty(txtUserId.Text))
                {
                    MessageBox.Show("You have to choose User to update");
                    return;
                }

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

                User user = context.Users.SingleOrDefault(p => p.UserId == Convert.ToInt32(txtUserId.Text));
                if (user != null)
                {
                    if (context.Users.Any(c => c.Username == txtUserName.Text.Trim() && c.UserId != Convert.ToInt32(txtUserId.Text)))
                    {
                        MessageBox.Show("Username already exists. Please choose another name.");
                        return;
                    }

                    //Thực hiện update
                    user.FullName = txtFullName.Text;
                    user.Username = txtUserName.Text;
                    user.Password = txtPassword.Text;
                    user.Address = txtAddress.Text;
                    user.Gender = rbMale.IsChecked == true;
                    user.Role = cboRole.SelectedItem.ToString();
                    user.Email = txtEmail.Text;

                    if (context.SaveChanges() > 0)
                    {
                        MessageBox.Show("Update successfully");
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Code không tồn tại hoặc đang để trống");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Hàm kiểm tra định dạng email hợp lệ
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Check input
                if (String.IsNullOrEmpty(txtUserId.Text))
                {
                    MessageBox.Show("You have to choose User to delete");
                    return;
                }

                // Hiển thị cảnh báo trước khi xóa
                MessageBoxResult result = MessageBox.Show(
                    "All related data will be lost. Are you sure you want to delete?",
                    "Confirm Deletion",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.No)
                {
                    return; // Hủy thao tác xóa
                }

                User user = context.Users.SingleOrDefault(p => p.UserId == Convert.ToInt32(txtUserId.Text));
                if (user == null)
                {
                    MessageBox.Show("Test ID does not exist.");
                    return;
                }

                // Xóa các dữ liệu liên quan trước khi xóa User
                context.Tests.RemoveRange(user.Tests);
                context.TestResults.RemoveRange(user.TestResults);
                context.Questions.RemoveRange(user.Questions);

                if (user != null)
                {
                    //Thực hiện delete
                    context.Users.Remove(user);
                    if (context.SaveChanges() > 0)
                    {
                        MessageBox.Show("Delete successfully");
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Code không tồn tại hoặc đang để trống");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
