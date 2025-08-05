using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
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
using Project_3.Models;

namespace Project_3
{
    /// <summary>
    /// Interaction logic for ForgotPassword.xaml
    /// </summary>
    public partial class ForgotPassword : Window
    {
        private int verificationCode;

        public ForgotPassword()
        {
            InitializeComponent();
        }

        EnglishQuizDbContext context = new EnglishQuizDbContext();

        private void btnSendEmail_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kiểm tra email hợp lệ
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra tài khoản có tồn tại với email đã nhập không
                //var user = context.Users.FirstOrDefault(u => u.Username == txtAccount.Text.Trim() && u.Email == txtEmail.Text.Trim());
                //if (user == null)
                //{
                //    MessageBox.Show("Account or email is incorrect.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                //    return;
                //}

                // Tạo mã xác nhận ngẫu nhiên gồm 6 số
                Random rnd = new Random();
                verificationCode = rnd.Next(100000, 999999);

                // Gửi email
                SendVerificationEmail(txtEmail.Text, verificationCode);

                MessageBox.Show("A verification code has been sent to your email.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending email: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kiểm tra input trống
                if (string.IsNullOrWhiteSpace(txtAccount.Text) ||
                    string.IsNullOrWhiteSpace(txtNewPassword.Password) ||
                    string.IsNullOrWhiteSpace(txtConfirmNumber.Password))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra mã số xác nhận đúng không
                if (txtConfirmNumber.Password != verificationCode.ToString())
                {
                    MessageBox.Show("Invalid verification code.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Kiểm tra tài khoản có tồn tại không
                var user = context.Users.FirstOrDefault(u => u.Username == txtAccount.Text.Trim());
                if (user == null)
                {
                    MessageBox.Show("Account does not exist.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                user.Password = txtNewPassword.Password;
                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Password updated successfully. You can now log in.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update password.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return System.Text.RegularExpressions.Regex.IsMatch(email, pattern);
        }

        private void SendVerificationEmail(string toEmail, int code)
        {
            string fromEmail = "tronghieuyb2003@gmail.com";  // Thay bằng email của bạn
            string fromPassword = "syna poow zqae qezu";  // Thay bằng mật khẩu ứng dụng

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = "Password Reset Verification Code";
            mail.Body = $"Your verification code is {code}. Please enter this code to reset your password.";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtAccount.Text = string.Empty;
            txtNewPassword.Password = string.Empty;
            txtEmail.Text = string.Empty;
            txtConfirmNumber.Password = string.Empty;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}
