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
    /// Interaction logic for TestResultsWindow.xaml
    /// </summary>
    public partial class TestResultsWindow : Window
    {
        private readonly int _resultId;
        private readonly EnglishQuizDbContext _context = new EnglishQuizDbContext();

        public TestResultsWindow(int resultId)
        {
            InitializeComponent();
            _resultId = resultId;
            LoadResult();
        }

        private void LoadResult()
        {
            var result = _context.TestResults
                .Include(tr => tr.Test)
                    .ThenInclude(t => t.TestQuestions)
                    .ThenInclude(tq => tq.Question)
                    .ThenInclude(q => q.Answers)
                .Include(tr => tr.TestDetails)
                    .ThenInclude(td => td.Question)
                .FirstOrDefault(tr => tr.ResultId == _resultId);

            if (result == null || result.Test == null || result.Test.TestQuestions == null)
            {
                MessageBox.Show("Test result not found!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
                return;
            }

            // Hiển thị tiêu đề bài thi
            lblTestTitle.Content = result.Test.Title;

            // **Lọc danh sách câu hỏi hợp lệ**
            var validQuestions = result.Test.TestQuestions
                .Where(tq => tq.Question != null &&
                             tq.Question.Answers.Count(a => a.IsCorrect) >= 1 &&  // Ít nhất 1 đáp án đúng
                             tq.Question.Answers.Count(a => !a.IsCorrect) >= 1)  // Ít nhất 1 đáp án sai
                .ToList();

            int totalQuestions = validQuestions.Count;
            int correctAnswers = 0;

            // Duyệt qua từng câu hỏi và hiển thị thông tin
            foreach (var detail in result.TestDetails)
            {
                StackPanel sp = new StackPanel { Margin = new Thickness(5) };

                // Hiển thị câu hỏi
                Label questionLabel = new Label
                {
                    Content = $"Q: {detail.Question?.Content}",
                    FontWeight = FontWeights.Bold
                };
                sp.Children.Add(questionLabel);

                // Lấy danh sách các đáp án đúng
                var correctAnswerList = detail.Question?.Answers
                    .Where(a => a.IsCorrect)
                    .Select(a => a.AnswerText)
                    .ToList();

                // Kiểm tra nếu có nhiều hơn 1 đáp án đúng, thì hiển thị bằng Checkbox
                if (correctAnswerList != null && correctAnswerList.Count > 1)
                {
                    foreach (var answer in detail.Question?.Answers)
                    {
                        CheckBox cb = new CheckBox
                        {
                            Content = answer.AnswerText,
                            IsChecked = detail.UserAnswer.Split(',').Contains(answer.AnswerText),
                            IsEnabled = false // Không cho chỉnh sửa
                        };

                        // Nếu đáp án này đúng, đổi màu thành xanh lá
                        if (correctAnswerList.Contains(answer.AnswerText))
                        {
                            cb.Foreground = System.Windows.Media.Brushes.Green;
                        }
                        else if (cb.IsChecked == true)
                        {
                            cb.Foreground = System.Windows.Media.Brushes.Red;
                        }

                        sp.Children.Add(cb);
                    }
                }
                else
                {
                    // Nếu chỉ có 1 đáp án đúng, hiển thị RadioButton như trước
                    RadioButton rb = new RadioButton
                    {
                        Content = detail.UserAnswer,
                        IsChecked = true,
                        IsEnabled = false // Không cho chỉnh sửa
                    };

                    if (correctAnswerList != null && correctAnswerList.Contains(detail.UserAnswer))
                    {
                        rb.Foreground = System.Windows.Media.Brushes.Green;
                        correctAnswers++;
                    }
                    else
                    {
                        rb.Foreground = System.Windows.Media.Brushes.Red;

                        // Hiển thị đáp án đúng
                        Label correctAnswerLabel = new Label
                        {
                            Content = $"Correct Answer: {correctAnswerList?.FirstOrDefault() ?? "N/A"}",
                            Foreground = System.Windows.Media.Brushes.Green
                        };
                        sp.Children.Add(correctAnswerLabel);
                    }

                    sp.Children.Add(rb);
                }

                ResultsPanel.Children.Add(sp);
            }

            decimal score = totalQuestions > 0 ? Math.Round((decimal)correctAnswers / totalQuestions * 10, 2) : 0;

            lblCorrectAnswers.Content = $"Correct answers: {correctAnswers} / {totalQuestions}";
            lblScore.Content = $"Score: {score}";
        }


        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
