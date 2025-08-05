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
    /// Interaction logic for ResultsInformation.xaml
    /// </summary>
    public partial class ResultsInformation : UserControl
    {
        private int _userId;
        private EnglishQuizDbContext _context;

        public ResultsInformation(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _context = new EnglishQuizDbContext();
            LoadResults();
        }

        private void LoadResults()
        {
            var results = _context.TestResults
                .Where(tr => tr.UserId == _userId)
                .Select(tr => new
                {
                    ResultId = tr.ResultId,
                    Title = tr.Test.Title,  // Tên bài thi
                    Score = tr.Score,       // Điểm số
                    TestDate = tr.TestDate  // Ngày thi
                })
                .OrderByDescending(tr => tr.TestDate) // Sắp xếp giảm dần theo ngày thi
                .ToList();

            dgResult.ItemsSource = results;
        }

        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            // Lấy kết quả đang được chọn trong DataGrid
            var selectedResult = dgResult.SelectedItem;

            if (selectedResult == null)
            {
                MessageBox.Show("Please select a test result to view details.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Lấy ResultId từ đối tượng được chọn
            int resultId = (int)selectedResult.GetType().GetProperty("ResultId").GetValue(selectedResult, null);

            // Mở cửa sổ TestResultsWindow với ResultId tương ứng
            TestResultsWindow testResultsWindow = new TestResultsWindow(resultId);
            testResultsWindow.ShowDialog();
        }
    }
}
