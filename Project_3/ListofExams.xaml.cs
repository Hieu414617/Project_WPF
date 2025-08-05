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
    /// Interaction logic for ListofExams.xaml
    /// </summary>
    public partial class ListofExams : UserControl
    {
        private int _userId;
        private EnglishQuizDbContext context = new EnglishQuizDbContext();

        public ListofExams(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Gọi hàm load dữ liệu
            LoadData();
        }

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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (cboFilter.SelectedValue == null)
            {
                MessageBox.Show("You have to choose Category");
                LoadData();
                return;
            }
            if (cboFilter.SelectedValue.ToString() == "0")
            {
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

        private void btnTakeTheTest_Click(object sender, RoutedEventArgs e)
        {
            int testId;
            var selectedTest = dgTest.SelectedItem as dynamic;

            if (selectedTest != null)
            {
                // Nếu có bài kiểm tra được chọn, lấy TestId từ bài đó
                testId = selectedTest.TestId;
            }
            else
            {
                // Nếu không chọn bài thi, tạo bài thi ngẫu nhiên
                testId = CreateRandomTest();
            }

            var test = context.Tests
                .Include(t => t.TestQuestions)
                    .ThenInclude(tq => tq.Question)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefault(t => t.TestId == testId);

            if (test == null)
            {
                MessageBox.Show("Test not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool hasValidQuestions = test.TestQuestions
                .Any(tq => tq.Question.Answers.Count(a => a.IsCorrect) >= 1 &&
                           tq.Question.Answers.Count(a => !a.IsCorrect) >= 1);

            if (!hasValidQuestions)
            {
                MessageBox.Show("The test does not have enough information for you to take. Please choose another test.",
                                "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Mở cửa sổ bài kiểm tra
            TestWindow testWindow = new TestWindow(testId, _userId);
            testWindow.Show();
        }

        private int CreateRandomTest()
        {
            var randomQuestions = context.Questions
                .Where(q => q.Answers.Count(a => a.IsCorrect) >= 1 && q.Answers.Count(a => !a.IsCorrect) >= 1)
                .OrderBy(q => Guid.NewGuid()) // Sắp xếp ngẫu nhiên
                .Take(5) // Lấy 5 câu hỏi ngẫu nhiên
                .ToList();

            if (!randomQuestions.Any())
            {
                MessageBox.Show("No valid questions available for a random test.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return -1;
            }

            // Đếm số bài kiểm tra có tên bắt đầu bằng "Random test"
            int existingRandomTests = context.Tests
                .Count(t => t.Title.StartsWith("Random test"));

            string testTitle = $"Random test {existingRandomTests + 1}"; // Đặt tên bài kiểm tra

            // Tạo một User đặc biệt để lưu CreatedBy = thời gian tạo (nếu cần)
            var specialUser = new User
            {
                Username = DateTime.Now.ToString("dd/MM/yyyy_ss/mm/HH"), // Lưu thời gian làm UserId
                Password = "random_test",  // Mặc định
                FullName = "System Generated",
                Gender = true,
                Role = "System"
            };

            context.Users.Add(specialUser);
            context.SaveChanges(); // Lưu để có UserId

            var randomTest = new Test
            {
                Title = testTitle, // Tên bài kiểm tra theo thứ tự
                CreatedBy = specialUser.UserId, // Dùng UserId đặc biệt làm thời gian
                CategoryId = 9,  // Gán CategoryId là 9
                Time = 10, // Mặc định thời gian làm bài là 10 phút
                TestQuestions = randomQuestions.Select(q => new TestQuestion { Question = q }).ToList()
            };

            context.Tests.Add(randomTest);
            context.SaveChanges();

            return randomTest.TestId;
        }


    }
}
