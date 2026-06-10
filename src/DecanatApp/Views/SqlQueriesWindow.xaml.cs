using DecanatApp.Repositories;
using System;
using System.Data;
using System.Windows;

namespace DecanatApp.Views
{
    public partial class SqlQueriesWindow : Window
    {
        private readonly SqlQueriesRepository _repository;

        // Поля для студентов
        private readonly StudentRepository _studentRepository;
        private DataTable _studentsTable;

        public SqlQueriesWindow()
        {
            InitializeComponent();

            _repository = new SqlQueriesRepository();
            _studentRepository = new StudentRepository();

            LoadStudentsData();
        }

        #region SELECT

        private void ExecuteSelectButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable result;

                if (SelectAllRadio.IsChecked == true)
                {
                    result = _repository.GetAllStudents();
                }
                else if (SelectByLastNameRadio.IsChecked == true)
                {
                    result = _repository.GetStudentsByLastName(LastNameTextBox.Text.Trim());
                }
                else if (FullSelectRadio.IsChecked == true)
                {
                    decimal minAvg = 3.0m;
                    decimal.TryParse(MinAvgTextBox.Text, out minAvg);

                    string groupFilter = GroupFilterTextBox.Text.Trim();

                    result = _repository.GetFullSelectQuery(minAvg, groupFilter);
                }
                else
                {
                    result = _repository.GetStudentsWithSpecialty();
                }

                SelectDataGrid.ItemsSource = result.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion

        #region AGGREGATE

        private void ExecuteAggregateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable result;

                if (AggregateRadio.IsChecked == true)
                {
                    result = _repository.GetStatistics();
                }
                else if (GroupByRadio.IsChecked == true)
                {
                    result = _repository.GetGroupsCount();
                }
                else if (HavingRadio.IsChecked == true)
                {
                    result = _repository.GetGroupsHaving();
                }
                else if (AvgGradeRadio.IsChecked == true)
                {
                    decimal avg = 0;
                    decimal.TryParse(AvgGradeThresholdTextBox.Text, out avg);
                    result = _repository.GetStudentsAverage(avg);
                }
                else if (OrderByRadio.IsChecked == true)
                {
                    result = _repository.GetAllStudents();
                    result.DefaultView.Sort = SortDescendingCheckBox.IsChecked == true
                        ? "Фамилия DESC"
                        : "Фамилия ASC";
                }
                else
                {
                    result = _repository.GetAllStudents();
                }

                AggregateDataGrid.ItemsSource = result.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion

        #region SUBQUERY

        private void ExecuteSubqueryButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable result;

                if (NonCorrelatedSubqueryRadio.IsChecked == true)
                {
                    result = _repository.GetExcellentStudents();
                }
                else
                {
                    result = _repository.GetStudentsWithAverage();
                }

                SubqueryDataGrid.ItemsSource = result.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion

        #region STUDENTS

        // Загрузка данных студентов
        private void LoadStudentsData()
        {
            try
            {
                _studentsTable = _studentRepository.ReadAllStudents();
                StudentsDataGrid.ItemsSource = _studentsTable.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void StudentsDataGrid_SelectionChanged(object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно оставить пустым или добавить логику при выборе
        }

        // Добавление нового студента
        private void BtnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            StudentDetailWindow detailWindow = new StudentDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadStudentsData();
            }
        }

        // Редактирование выбранного студента
        private void BtnEditStudent_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = StudentsDataGrid.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите студента для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            StudentDetailWindow detailWindow = new StudentDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadStudentsData();
            }
        }

        // Удаление студента
        private void BtnDeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = StudentsDataGrid.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите студента для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string fullName = $"{selectedRow["Фамилия"]} {selectedRow["Имя"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить студента {fullName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    _studentRepository.DeleteStudent(id);
                    LoadStudentsData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                                   "Ошибка", MessageBoxButton.OK,
                                   MessageBoxImage.Error);
                }
            }
        }

        // Обновление данных студентов
        private void BtnRefreshStudents_Click(object sender, RoutedEventArgs e)
        {
            LoadStudentsData();
        }

        #endregion

        #region SERVICE

        private void ShowError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        #endregion
    }
}