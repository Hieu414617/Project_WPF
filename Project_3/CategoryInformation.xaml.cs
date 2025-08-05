using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for CategoryInformation.xaml
    /// </summary>
    public partial class CategoryInformation : UserControl
    {
        public CategoryInformation()
        {
            InitializeComponent();
            LoadData();
        }

        EnglishQuizDbContext context = new EnglishQuizDbContext();

        private void LoadData()
        {
            try
            {
                var data = context.Categories.
                    Select(p => new
                    {
                        p.CategoryId,
                        p.CategoryName
                    }).ToList();

                dgCategory.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCategory.SelectedIndex == -1)
            {
                return;
            }

            var item = dgCategory.SelectedItem as dynamic;
            txtId.Text = item.CategoryId.ToString();
            txtName.Text = item.CategoryName.ToString();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                // Kiểm tra xem CategoryName đã tồn tại chưa
                if (context.Categories.Any(c => c.CategoryName == txtName.Text))
                {
                    MessageBox.Show("Category name already exists. Please choose another name.");
                    return;
                }

                Category category = new Category()
                {
                    CategoryName = txtName.Text
                };

                // Thêm vào database
                context.Categories.Add(category);
                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Added successfully");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n" + ex.InnerException?.Message);
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtId.Text = "";
            txtName.Text = "";
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kiểm tra xem ID đã được chọn chưa
                if (String.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("You have to choose a category to update.");
                    return;
                }

                int categoryId = Convert.ToInt32(txtId.Text);
                string newCategoryName = txtName.Text.Trim();

                if (string.IsNullOrWhiteSpace(newCategoryName))
                {
                    MessageBox.Show("Category name cannot be empty.");
                    return;
                }

                Category category = context.Categories.SingleOrDefault(p => p.CategoryId == categoryId);
                if (category != null)
                {
                    // Kiểm tra nếu tên mới trùng với tên của một category khác
                    if (context.Categories.Any(c => c.CategoryName == newCategoryName && c.CategoryId != categoryId))
                    {
                        MessageBox.Show("Category name already exists. Please choose another name.");
                        return;
                    }

                    // Thực hiện cập nhật
                    category.CategoryName = newCategoryName;

                    if (context.SaveChanges() > 0)
                    {
                        MessageBox.Show("Update successfully");
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Category does not exist.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Check input
                if (String.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("You have to choose Category to delete");
                    return;
                }

                // Hiển thị cảnh báo trước khi xóa
                MessageBoxResult result = MessageBox.Show(
                    "All related test data will be lost. Are you sure you want to delete?",
                    "Confirm Deletion",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.No)
                {
                    return; // Hủy thao tác xóa
                }

                Category category = context.Categories.SingleOrDefault(p => p.CategoryId == Convert.ToInt32(txtId.Text));
                if (category == null)
                {
                    MessageBox.Show("Category ID does not exist.");
                    return;
                }

                // Xóa các dữ liệu liên quan trước khi xóa User
                context.Tests.RemoveRange(category.Tests);

                if (category != null)
                {
                    //Thực hiện delete
                    context.Categories.Remove(category);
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
