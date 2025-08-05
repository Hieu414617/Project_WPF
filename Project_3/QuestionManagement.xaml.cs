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
    /// Interaction logic for QuestionManagement.xaml
    /// </summary>
    public partial class QuestionManagement : Window
    {
        private readonly EnglishQuizDbContext context = new EnglishQuizDbContext();
        private readonly Test selectedTest;

        public QuestionManagement(Test test)
        {
            InitializeComponent();
            selectedTest = test;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Tải lại danh sách câu hỏi từ database để đảm bảo cập nhật mới nhất
                selectedTest.TestQuestions = context.TestQuestions
                    .Include(tq => tq.Question)
                    .Where(tq => tq.TestId == selectedTest.TestId)
                    .ToList();

                // Gán lại danh sách câu hỏi vào DataGrid
                dgQuestion.ItemsSource = selectedTest.TestQuestions.Select(tq => tq.Question).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void dgQuestion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgQuestion.SelectedItem is Question selectedQuestion)
            {
                txtQuestionId.Text = selectedQuestion.QuestionId.ToString();
                txtQuestion.Text = selectedQuestion.Content;

                // Load trực tiếp danh sách Answer thay vì anonymous type
                var answers = context.Answers
                    .Where(a => a.QuestionId == selectedQuestion.QuestionId)
                    .ToList();

                dgAnswer.ItemsSource = answers;
            }
        }

        private void dgAnswer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAnswer.SelectedItem is Answer selectedAnswer)
            {
                txtAnswer.Text = selectedAnswer.AnswerText;
                rbTrue.IsChecked = selectedAnswer.IsCorrect;
                rbFalse.IsChecked = !selectedAnswer.IsCorrect;
            }
            else
            {
                txtAnswer.Clear();
                rbTrue.IsChecked = false;
                rbFalse.IsChecked = false;
            }
        }

        private void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string questionText = txtQuestion.Text.Trim();

                // Kiểm tra nếu nội dung câu hỏi rỗng
                if (string.IsNullOrWhiteSpace(questionText))
                {
                    MessageBox.Show("Please enter a question to add.");
                    return;
                }

                // Kiểm tra nếu câu hỏi đã tồn tại trong bài kiểm tra
                if (selectedTest.TestQuestions.Any(q => q.Question.Content.Equals(questionText, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("This question already exists in the test.");
                    return;
                }

                // Tạo câu hỏi mới
                Question newQuestion = new Question
                {
                    Content = questionText,
                    CreatedBy = 1 // ID người tạo, có thể thay bằng user hiện tại
                };

                // Thêm câu hỏi vào context
                context.Questions.Add(newQuestion);
                context.SaveChanges(); // Lưu vào database để có QuestionId

                // Tạo liên kết giữa Test và Question trong bảng TestQuestions
                TestQuestion newTestQuestion = new TestQuestion
                {
                    TestId = selectedTest.TestId,
                    QuestionId = newQuestion.QuestionId,
                    OrderIndex = selectedTest.TestQuestions.Count + 1 // Đánh số thứ tự
                };

                context.TestQuestions.Add(newTestQuestion);
                context.SaveChanges();

                MessageBox.Show("Question added successfully.");
                LoadData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateQuestion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kiểm tra input
                string questionText = txtQuestion.Text.Trim();

                if (string.IsNullOrWhiteSpace(questionText))
                {
                    MessageBox.Show("Please enter a question to update.");
                    return;
                }

                if (!int.TryParse(txtQuestionId.Text, out int questionId))
                {
                    MessageBox.Show("Invalid Question ID.");
                    return;
                }

                // Kiểm tra xem câu hỏi mới đã tồn tại trong bài kiểm tra chưa
                if (selectedTest.TestQuestions.Any(q => q.QuestionId != questionId &&
                                                        q.Question.Content.Equals(questionText, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("This question already exists in the test.");
                    return;
                }

                // Lấy câu hỏi từ database
                Question question = context.Questions.SingleOrDefault(q => q.QuestionId == questionId);
                if (question != null)
                {
                    // Cập nhật nội dung câu hỏi
                    question.Content = questionText;
                    context.SaveChanges(); // Lưu thay đổi vào database

                    // Cập nhật lại danh sách câu hỏi trong selectedTest
                    var updatedQuestion = selectedTest.TestQuestions.FirstOrDefault(q => q.QuestionId == questionId);
                    if (updatedQuestion != null)
                    {
                        updatedQuestion.Question.Content = questionText;
                    }

                    // **Refresh lại DataGrid**
                    LoadData();
                    dgQuestion.Items.Refresh();

                    MessageBox.Show("Update successfully.");
                }
                else
                {
                    MessageBox.Show("Question does not exist.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n" + ex.InnerException?.Message);
            }
        }

        private void DeleteQuestion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtQuestionId.Text))
                {
                    MessageBox.Show("Please select a question to delete.");
                    return;
                }

                if (!int.TryParse(txtQuestionId.Text, out int questionId))
                {
                    MessageBox.Show("Invalid Question ID.");
                    return;
                }

                // Xác nhận với người dùng trước khi xóa
                var confirmResult = MessageBox.Show("Are you sure you want to delete this question and all related data?",
                                                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (confirmResult != MessageBoxResult.Yes)
                {
                    return;
                }

                // Tìm câu hỏi trong database
                var question = context.Questions
                                      .Include(q => q.Answers)        // Load danh sách câu trả lời
                                      .Include(q => q.TestDetails)    // Load dữ liệu TestDetails
                                      .Include(q => q.TestQuestions)  // Load dữ liệu TestQuestions
                                      .SingleOrDefault(q => q.QuestionId == questionId);

                if (question != null)
                {
                    // Xóa tất cả câu trả lời liên quan
                    context.Answers.RemoveRange(question.Answers);

                    // Xóa tất cả dữ liệu trong TestDetails liên quan đến câu hỏi
                    context.TestDetails.RemoveRange(question.TestDetails);

                    // Xóa tất cả liên kết giữa câu hỏi và bài thi trong bảng TestQuestions
                    context.TestQuestions.RemoveRange(question.TestQuestions);

                    // Xóa câu hỏi khỏi database
                    context.Questions.Remove(question);
                    context.SaveChanges();

                    MessageBox.Show("Question and all related data deleted successfully.");

                    // Cập nhật lại danh sách hiển thị
                    LoadData();
                    dgQuestion.Items.Refresh();


                }
                else
                {
                    MessageBox.Show("Question not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n" + ex.InnerException?.Message);
            }
        }

        private void ResetQuestion_Click(object sender, RoutedEventArgs e)
        {
            txtQuestionId.Text = "";
            txtQuestion.Text = "";
        }

        private void AddAnswer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string answerText = txtAnswer.Text.Trim();
                bool? isCorrect = rbTrue.IsChecked;

                // Kiểm tra xem đã chọn câu trả lời chưa
                if (dgQuestion.SelectedItem is null)
                {
                    MessageBox.Show("Please select a question to add the answer to.");
                    return;
                }

                if (String.IsNullOrEmpty(txtAnswer.Text) ||
                    (rbTrue.IsChecked == false && rbFalse.IsChecked == false))
                {
                    MessageBox.Show("You have to Fill all Answer data to add");
                    return;
                }

                var selectedQuestionData = dgQuestion.SelectedItem;
                int selectedQuestionId = (int)selectedQuestionData.GetType().GetProperty("QuestionId").GetValue(selectedQuestionData, null);

                // Lấy danh sách đáp án của câu hỏi này
                var existingAnswers = context.Answers.Where(a => a.QuestionId == selectedQuestionId).ToList();

                // Kiểm tra trùng câu trả lời trong cùng 1 câu hỏi
                if (existingAnswers.Any(a => a.AnswerText.Equals(answerText, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("You must enter a different answer.");
                    return;
                }

                // Kiểm tra nếu chọn "True" mà đã có một đáp án khác là "True"
                //if (isCorrect == true && existingAnswers.Any(a => a.IsCorrect))
                //{
                //    MessageBox.Show("You must change the other answer from true to false.");
                //    return;
                //}

                // Thêm đáp án mới
                Answer newAnswer = new Answer
                {
                    QuestionId = selectedQuestionId,
                    AnswerText = answerText,
                    IsCorrect = (bool)isCorrect
                };

                context.Answers.Add(newAnswer);
                context.SaveChanges();

                // Load lại đáp án cho câu hỏi đã chọn
                dgAnswer.ItemsSource = context.Answers
                    .Where(a => a.QuestionId == selectedQuestionId)
                    .Select(a => new
                    {
                        a.AnswerId,
                        a.QuestionId,
                        a.AnswerText,
                        a.IsCorrect
                    }).ToList();

                MessageBox.Show("Answer added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateAnswer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgAnswer.SelectedItem is null)
                {
                    MessageBox.Show("Please select an answer to update.");
                    return;
                }

                var selectedAnswerData = dgAnswer.SelectedItem;
                int selectedAnswerId = (int)selectedAnswerData.GetType().GetProperty("AnswerId").GetValue(selectedAnswerData, null);

                var answerToUpdate = context.Answers.SingleOrDefault(a => a.AnswerId == selectedAnswerId);
                if (answerToUpdate is null)
                {
                    MessageBox.Show("Selected answer not found.");
                    return;
                }

                string newAnswerText = txtAnswer.Text.Trim();
                bool? newIsCorrect = rbTrue.IsChecked;

                if (string.IsNullOrEmpty(newAnswerText) || (rbTrue.IsChecked == false && rbFalse.IsChecked == false))
                {
                    MessageBox.Show("You have to fill all answer data to update.");
                    return;
                }

                var existingAnswers = context.Answers.Where(a => a.QuestionId == answerToUpdate.QuestionId && a.AnswerId != selectedAnswerId).ToList();
                if (existingAnswers.Any(a => a.AnswerText.Equals(newAnswerText, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("You must enter a different answer.");
                    return;
                }

                //if (newIsCorrect == true && existingAnswers.Any(a => a.IsCorrect))
                //{
                //    MessageBox.Show("You must change the other answer from true to false.");
                //    return;
                //}

                answerToUpdate.AnswerText = newAnswerText;
                answerToUpdate.IsCorrect = (bool)newIsCorrect;

                context.SaveChanges();

                // **Cập nhật danh sách mà không chọn lại dòng**
                dgAnswer.SelectedItem = null;
                dgAnswer.ItemsSource = context.Answers
                    .Where(a => a.QuestionId == answerToUpdate.QuestionId)
                    .ToList();

                // **Xóa nội dung nhập để tránh dữ liệu cũ**
                txtAnswer.Clear();
                rbTrue.IsChecked = false;
                rbFalse.IsChecked = false;

                MessageBox.Show("Answer updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void DeleteAnswer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgAnswer.SelectedItem is null)
                {
                    MessageBox.Show("Please select an answer to delete.");
                    return;
                }

                var selectedAnswerData = dgAnswer.SelectedItem;
                int selectedAnswerId = (int)selectedAnswerData.GetType().GetProperty("AnswerId").GetValue(selectedAnswerData, null);

                var answerToDelete = context.Answers.SingleOrDefault(a => a.AnswerId == selectedAnswerId);
                if (answerToDelete is null)
                {
                    MessageBox.Show("Selected answer not found.");
                    return;
                }

                var existingAnswers = context.Answers.Where(a => a.QuestionId == answerToDelete.QuestionId && a.AnswerId != selectedAnswerId).ToList();

                if (answerToDelete.IsCorrect && !existingAnswers.Any(a => a.IsCorrect))
                {
                    MessageBox.Show("You cannot delete the only correct answer.");
                    return;
                }

                var confirmResult = MessageBox.Show("Are you sure you want to delete this answer?",
                                                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (confirmResult != MessageBoxResult.Yes)
                {
                    return;
                }

                context.Answers.Remove(answerToDelete);
                context.SaveChanges();

                MessageBox.Show("Answer deleted successfully.");

                // **Cập nhật danh sách mà không chọn lại dòng**
                dgAnswer.SelectedItem = null;
                dgAnswer.ItemsSource = context.Answers
                    .Where(a => a.QuestionId == answerToDelete.QuestionId)
                    .ToList();

                // **Xóa nội dung nhập để tránh dữ liệu cũ**
                txtAnswer.Clear();
                rbTrue.IsChecked = false;
                rbFalse.IsChecked = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void ResetAnswer_Click(object sender, RoutedEventArgs e)
        {
            txtAnswer.Text = "";
            rbTrue.IsChecked = false;
            rbFalse.IsChecked = false;
        }
    }
}
