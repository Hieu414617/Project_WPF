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
using System.Windows.Threading;

namespace Project_3
{
    /// <summary>
    /// Interaction logic for TestWindow.xaml
    /// </summary>
    public partial class TestWindow : Window
    {
        private int _testId;
        private int _userId;
        private int _timeRemaining;
        private DispatcherTimer _timer;
        private EnglishQuizDbContext _context;

        public TestWindow(int testId, int userId)
        {
            InitializeComponent();
            _testId = testId;
            _userId = userId;
            _context = new EnglishQuizDbContext();

            LoadTest();
            StartTimer();

            this.Closing += TestWindow_Closing;
        }

        private bool _isSubmitted = false;
        private void TestWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isSubmitted) // Chỉ cảnh báo nếu bài thi chưa được nộp
            {
                var result = MessageBox.Show(
                    "Your entire progress will not be saved. Are you sure you want to exit?",
                    "Confirm Exit",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true; // Hủy đóng cửa sổ nếu chọn "No"
                }
            }
        }

        private void LoadTest()
        {
            var test = _context.Tests
                .Include(t => t.TestQuestions)
                .ThenInclude(tq => tq.Question)
                .ThenInclude(q => q.Answers)
                .FirstOrDefault(t => t.TestId == _testId);

            if (test == null)
            {
                MessageBox.Show("Test not found!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
                return;
            }

            lblTitle.Content = test.Title;
            _timeRemaining = test.Time * 60; // Chuyển phút thành giây
            lblTime.Content = $"Time: {test.Time}:00";

            // Lấy danh sách câu hỏi và xáo trộn thứ tự
            var shuffledQuestions = test.TestQuestions.OrderBy(q => Guid.NewGuid()).ToList();

            int index = 1;
            foreach (var tq in shuffledQuestions)
            {
                var question = tq.Question;

                // Bỏ qua câu hỏi không hợp lệ (không có đủ đáp án đúng và sai)
                if (!(question.Answers.Any(a => a.IsCorrect) && question.Answers.Any(a => !a.IsCorrect)))
                {
                    continue;
                }

                StackPanel sp = new StackPanel();
                Label lblQuestion = new Label { Content = $"Question {index}: {question.Content}" };
                sp.Children.Add(lblQuestion);

                var correctAnswersCount = question.Answers.Count(a => a.IsCorrect);

                foreach (var answer in question.Answers)
                {
                    if (correctAnswersCount > 1)
                    {
                        // Nếu có nhiều đáp án đúng -> dùng CheckBox
                        CheckBox cb = new CheckBox
                        {
                            Content = answer.AnswerText,
                            Tag = answer // Lưu đối tượng Answer để xử lý sau
                        };
                        sp.Children.Add(cb);
                    }
                    else
                    {
                        // Nếu chỉ có 1 đáp án đúng -> dùng RadioButton
                        RadioButton rb = new RadioButton
                        {
                            Content = answer.AnswerText,
                            GroupName = $"Question{index}",
                            Tag = answer // Lưu đối tượng Answer để xử lý sau
                        };
                        sp.Children.Add(rb);
                    }
                }

                QuestionPanel.Children.Add(sp);
                index++;
            }
        }


        private void StartTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _timeRemaining--;

            if (_timeRemaining <= 0)
            {
                MessageBox.Show("Time's up! Your test is being submitted.", "Time Up", MessageBoxButton.OK, MessageBoxImage.Information);
                SubmitTest();
            }

            int minutes = _timeRemaining / 60;
            int seconds = _timeRemaining % 60;
            lblTime.Content = $"Time: {minutes}:{seconds:D2}";
        }


        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            _isSubmitted = true;
            SubmitTest();
        }

        private void SubmitTest()
        {
            var unansweredQuestions = new List<int>(); // Danh sách các câu chưa trả lời
            int index = 1;
            bool allAnswered = true;

            foreach (var stackPanel in QuestionPanel.Children.OfType<StackPanel>())
            {
                bool answered = stackPanel.Children.OfType<RadioButton>().Any(rb => rb.IsChecked == true);
                if (!answered)
                {
                    unansweredQuestions.Add(index);
                    allAnswered = false;
                }
                index++;
            }

            if (!allAnswered)
            {
                var result = MessageBox.Show(
                    "You have not answered all the questions, are you sure you want to submit?",
                    "Warning",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.No)
                {
                    return; // Không submit nếu chọn "No"
                }
            }
            else
            {
                var confirmResult = MessageBox.Show(
                    "Are you sure you want to submit the test?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (confirmResult == MessageBoxResult.No)
                {
                    return; // Không submit nếu chọn "No"
                }
            }

            SaveTestResult(); // Gọi phương thức lưu kết quả bài thi
        }

        private void SaveTestResult()
        {
            var testResult = new TestResult
            {
                UserId = _userId,
                TestId = _testId,
                TestDate = DateTime.Now
            };

            _context.TestResults.Add(testResult);
            _context.SaveChanges(); // Lưu để lấy `ResultId`

            int correctAnswers = 0;
            int totalQuestions = 0;

            foreach (var stackPanel in QuestionPanel.Children.OfType<StackPanel>())
            {
                totalQuestions++;
                var selectedCheckboxes = stackPanel.Children.OfType<CheckBox>().Where(cb => cb.IsChecked == true).ToList();
                var selectedRadio = stackPanel.Children.OfType<RadioButton>().FirstOrDefault(rb => rb.IsChecked == true);

                var question = stackPanel.Children.OfType<Label>().FirstOrDefault()?.Content?.ToString();
                if (string.IsNullOrEmpty(question))
                {
                    continue;
                }

                // Lấy danh sách đáp án đúng
                var allAnswers = stackPanel.Children.OfType<CheckBox>().Select(cb => cb.Tag as Answer)
                                .Concat(stackPanel.Children.OfType<RadioButton>().Select(rb => rb.Tag as Answer))
                                .Where(a => a != null).ToList();
                var correctAnswersList = allAnswers.Where(a => a.IsCorrect).ToList();
                var selectedAnswers = selectedCheckboxes.Select(cb => cb.Tag as Answer)
                                     .Concat(new[] { selectedRadio?.Tag as Answer })
                                     .Where(a => a != null).ToList();

                bool isCorrect = selectedAnswers.Count == correctAnswersList.Count &&
                                 !selectedAnswers.Except(correctAnswersList).Any();

                if (isCorrect) correctAnswers++;

                var testDetail = new TestDetail
                {
                    ResultId = testResult.ResultId,
                    QuestionId = correctAnswersList.FirstOrDefault()?.QuestionId,
                    UserAnswer = string.Join(", ", selectedAnswers.Select(a => a.AnswerText)),
                    IsCorrect = isCorrect
                };
                _context.TestDetails.Add(testDetail);
            }

            testResult.Score = totalQuestions > 0 ? Math.Round((decimal)correctAnswers / totalQuestions * 10, 2) : 0;
            _context.SaveChanges(); // Lưu tất cả TestDetail và cập nhật điểm số

            // Mở cửa sổ kết quả
            TestResultsWindow resultWindow = new TestResultsWindow(testResult.ResultId);
            resultWindow.Show();
            this.Close(); // Đóng cửa sổ bài thi
        }


    }
}
