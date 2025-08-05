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
    /// Interaction logic for TestManagement.xaml
    /// </summary>
    public partial class TestManagement : UserControl
    {
        public TestManagement()
        {
            InitializeComponent();
            LoadData();
        }

        EnglishQuizDbContext context = new EnglishQuizDbContext();

        private void LoadData()
        {
            try
            {
                var data = context.Tests.
                    Select(p => new
                    {
                        p.TestId,
                        p.Title,
                        CreatedByName = p.CreatedByNavigation != null ? p.CreatedByNavigation.Username : "Unknown", // Lấy FullName
                        CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown", // Lấy tên danh mục
                        p.Time
                    }).ToList();

                dgTest.ItemsSource = data;

                // Load Category
                var data2 = context.Categories.ToList();

                data2.Insert(0, new Category() { CategoryId = 0, CategoryName = "All School" });

                cboFilter.ItemsSource = data2;
                cboFilter.DisplayMemberPath = "CategoryName";
                cboFilter.SelectedValuePath = "CategoryId";
                //cboFilter.SelectedIndex = 0;

                var data3 = context.Categories.ToList();
                cboCategory.ItemsSource = data3;
                cboCategory.DisplayMemberPath = "CategoryName";
                cboCategory.SelectedValuePath = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (cboFilter.SelectedValue == null || cboFilter.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("You have to choose Category");
                LoadData();
                return;
            }
            var data = context.Tests
                    .Where(p => p.CategoryId == Convert.ToInt32(cboFilter.SelectedValue))
                    .Select(p => new
                    {
                        p.TestId,
                        p.Title,
                        CreatedByName = p.CreatedByNavigation != null ? p.CreatedByNavigation.Username : "Unknown", // Lấy FullName
                        CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown", // Lấy tên danh mục
                        p.Time
                    })
                    .ToList();

            dgTest.ItemsSource = data;
        }

        private void dgTest_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgTest.SelectedIndex == -1)
            {
                return;
            }

            var item = dgTest.SelectedItem as dynamic;
            txtTestId.Text = item.TestId.ToString();
            txtTitle.Text = item.Title.ToString();
            txtCreatedBy.Text = item.CreatedByName.ToString();
            cboCategory.Text = item.CategoryName.ToString();
            txtTime.Text = item.Time.ToString();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Check input
                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtCreatedBy.Text) ||
                    cboCategory.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(txtTime.Text))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                // Tìm UserId dựa vào Username
                var user = context.Users.FirstOrDefault(u => u.Username == txtCreatedBy.Text);
                if (user == null)
                {
                    MessageBox.Show("User not found.");
                    return;
                }

                // Chuyển đổi thời gian thành số nguyên
                if (!int.TryParse(txtTime.Text, out int timeValue))
                {
                    MessageBox.Show("Time must be a number.");
                    return;
                }

                int selectedCategoryId = (int)cboCategory.SelectedValue;

                // Kiểm tra xem có test nào trùng Title và CategoryId không
                if (context.Tests.Any(t => t.Title == txtTitle.Text && t.CategoryId == selectedCategoryId))
                {
                    MessageBox.Show("A test with the same title already exists in this category. Please choose another title.");
                    return;
                }

                // Tạo Test mới
                Test test = new Test()
                {
                    Title = txtTitle.Text,
                    CreatedBy = user.UserId, // Lưu UserId thay vì Username
                    CategoryId = selectedCategoryId, // Lấy CategoryId từ SelectedValue
                    Time = timeValue
                };

                // Thực hiện Add
                context.Tests.Add(test);
                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Add successfully");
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
            txtTestId.Text = "";
            txtTitle.Text = "";
            txtCreatedBy.Text = "";
            cboCategory.SelectedValue = 0;
            txtTime.Text = "";
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Check input
                if (String.IsNullOrEmpty(txtTestId.Text))
                {
                    MessageBox.Show("Please choose a test to update.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtCreatedBy.Text) ||
                    cboCategory.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(txtTime.Text))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                // Tìm UserId dựa vào Username
                var user = context.Users.FirstOrDefault(u => u.Username == txtCreatedBy.Text);
                if (user == null)
                {
                    MessageBox.Show("User not found.");
                    return;
                }

                // Chuyển đổi thời gian thành số nguyên
                if (!int.TryParse(txtTime.Text, out int timeValue))
                {
                    MessageBox.Show("Time must be a number.");
                    return;
                }

                int testId = Convert.ToInt32(txtTestId.Text);
                int selectedCategoryId = (int)cboCategory.SelectedValue;
                string newTitle = txtTitle.Text.Trim();

                Test test = context.Tests.SingleOrDefault(p => p.TestId == testId);
                if (test != null)
                {
                    // Kiểm tra nếu có Test khác cùng Title và CategoryId
                    if (context.Tests.Any(t => t.Title == newTitle && t.CategoryId == selectedCategoryId && t.TestId != testId))
                    {
                        MessageBox.Show("A test with the same title already exists in this category. Please choose another title.");
                        return;
                    }

                    test.Title = newTitle;
                    test.CreatedBy = user.UserId;
                    test.CategoryId = selectedCategoryId;
                    test.Time = timeValue;

                    if (context.SaveChanges() > 0)
                    {
                        MessageBox.Show("Update successfully");
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Test does not exist.");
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
                // Kiểm tra input
                if (string.IsNullOrWhiteSpace(txtTestId.Text))
                {
                    MessageBox.Show("Please enter Test ID to delete.");
                    return;
                }

                // Chuyển đổi TestId thành số
                if (!int.TryParse(txtTestId.Text, out int testId))
                {
                    MessageBox.Show("Invalid Test ID.");
                    return;
                }

                // Tìm Test theo TestId
                Test test = context.Tests
                    .Include(t => t.TestResults) // Load TestResults
                    .Include(t => t.TestQuestions) // Load TestQuestions
                    .ThenInclude(tq => tq.Question) // Load Questions liên quan
                    .SingleOrDefault(t => t.TestId == testId);

                if (test == null)
                {
                    MessageBox.Show("Test ID does not exist.");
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

                // Xóa dữ liệu liên quan
                context.TestResults.RemoveRange(test.TestResults); // Xóa TestResults
                context.TestQuestions.RemoveRange(test.TestQuestions); // Xóa TestQuestions

                // Lấy danh sách câu hỏi thuộc test
                var relatedQuestions = test.TestQuestions.Select(tq => tq.Question).ToList();

                // Xóa câu hỏi nếu không thuộc bài kiểm tra nào khác
                foreach (var question in relatedQuestions)
                {
                    bool isUsedElsewhere = context.TestQuestions.Any(tq => tq.QuestionId == question.QuestionId && tq.TestId != testId);
                    if (!isUsedElsewhere)
                    {
                        context.Questions.Remove(question);
                    }
                }

                // Xóa Test
                context.Tests.Remove(test);

                if (context.SaveChanges() > 0)
                {
                    MessageBox.Show("Delete successfully");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgTest.SelectedItem is not null)
                {
                    var selectedTestData = dgTest.SelectedItem; // Lấy object được chọn
                    int selectedTestId = (int)selectedTestData.GetType().GetProperty("TestId").GetValue(selectedTestData, null);

                    var selectedTest = context.Tests
                        .Include(t => t.TestQuestions) // Load danh sách TestQuestions
                        .ThenInclude(tq => tq.Question) // Load câu hỏi từ TestQuestion
                        .FirstOrDefault(t => t.TestId == selectedTestId);

                    if (selectedTest != null)
                    {
                        QuestionManagement questionWindow = new QuestionManagement(selectedTest);
                        questionWindow.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("No test selected");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
