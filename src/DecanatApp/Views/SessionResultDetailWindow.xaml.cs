using DecanatApp.Repositories;
using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DecanatApp.Views
{
    public partial class SessionResultDetailWindow : Window
    {
        private SessionResultsRepository sessionResultRepo;
        private DataRow sessionResultRow;
        private bool isEditMode;

        public SessionResultDetailWindow()
        {
            InitializeComponent();
            sessionResultRepo = new SessionResultsRepository();
            isEditMode = false;
            LoadComboBoxes();
        }

        public SessionResultDetailWindow(DataRow row) : this()
        {
            sessionResultRow = row;
            isEditMode = true;
            LoadSessionResultData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загрузка студентов
                DataTable studentsTable = sessionResultRepo.GetAllStudents();
                cboStudent.ItemsSource = studentsTable.DefaultView;

                // Загрузка ведомостей
                DataTable statementsTable = sessionResultRepo.GetAllStatements();
                cboStatement.ItemsSource = statementsTable.DefaultView;

                // Загрузка статусов
                DataTable statusesTable = sessionResultRepo.GetAllStatuses();
                cboStatus.ItemsSource = statusesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSessionResultData()
        {
            if (sessionResultRow != null)
            {
                txtID.Text = sessionResultRow["ID"].ToString();

                // Установка выбранного студента
                if (sessionResultRow["ID_Студента"] != DBNull.Value)
                {
                    int studentId = Convert.ToInt32(sessionResultRow["ID_Студента"]);
                    var selectedItem = cboStudent.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == studentId);
                    cboStudent.SelectedItem = selectedItem;
                }

                // Установка выбранной ведомости
                if (sessionResultRow["ID_Ведомости"] != DBNull.Value)
                {
                    int statementId = Convert.ToInt32(sessionResultRow["ID_Ведомости"]);
                    var selectedItem = cboStatement.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == statementId);
                    cboStatement.SelectedItem = selectedItem;
                }

                // Установка выбранного статуса
                if (sessionResultRow["ID_Статуса"] != DBNull.Value)
                {
                    int statusId = Convert.ToInt32(sessionResultRow["ID_Статуса"]);
                    var selectedItem = cboStatus.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == statusId);
                    cboStatus.SelectedItem = selectedItem;
                }

                // Установка оценки
                if (sessionResultRow["Оценка"] != DBNull.Value)
                {
                    string grade = sessionResultRow["Оценка"].ToString();
                    var selectedItem = cboGrade.Items.Cast<ComboBoxItem>()
                        .FirstOrDefault(item => item.Content.ToString() == grade);
                    if (selectedItem != null)
                        cboGrade.SelectedItem = selectedItem;
                    else
                        cboGrade.Text = grade;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (cboStudent.SelectedItem == null)
                {
                    MessageBox.Show("Выберите студента!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboStudent.Focus();
                    return;
                }

                if (cboStatement.SelectedItem == null)
                {
                    MessageBox.Show("Выберите ведомость!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboStatement.Focus();
                    return;
                }

                if (cboStatus.SelectedItem == null)
                {
                    MessageBox.Show("Выберите статус!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboStatus.Focus();
                    return;
                }

                int studentId = (int)cboStudent.SelectedValue;
                int statementId = (int)cboStatement.SelectedValue;
                int statusId = (int)cboStatus.SelectedValue;

                // Получение оценки (может быть пустой)
                string grade = null;
                if (cboGrade.SelectedItem != null)
                {
                    grade = ((ComboBoxItem)cboGrade.SelectedItem).Content.ToString();
                }
                else if (!string.IsNullOrWhiteSpace(cboGrade.Text))
                {
                    grade = cboGrade.Text.Trim();
                }

                // Проверка оценки по CHECK constraint
                if (!string.IsNullOrEmpty(grade))
                {
                    string[] validGrades = sessionResultRepo.GetValidGrades();
                    if (!validGrades.Contains(grade))
                    {
                        MessageBox.Show($"Недопустимая оценка '{grade}'! Допустимые значения: 2, 3, 4, 5, Зачет, Незачет",
                                       "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                if (isEditMode)
                {
                    // Обновление существующего результата
                    int id = Convert.ToInt32(txtID.Text);
                    sessionResultRepo.UpdateSessionResult(id, grade, statusId, statementId, studentId);
                    MessageBox.Show("Данные результата успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового результата
                    int newId = sessionResultRepo.CreateSessionResult(grade, statusId, statementId, studentId);
                    MessageBox.Show($"Результат успешно добавлен! ID = {newId}", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}