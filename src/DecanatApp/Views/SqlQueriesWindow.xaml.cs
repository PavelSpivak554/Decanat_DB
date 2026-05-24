using DecanatApp.Repositories;
using System;
using System.Data;
using System.Windows;

namespace DecanatApp.Views
{
    public partial class SqlQueriesWindow : Window
    {
        private readonly SqlQueriesRepository _repository;

        public SqlQueriesWindow()
        {
            InitializeComponent();

            _repository = new SqlQueriesRepository();
        }

        #region SELECT

        private void ExecuteSelectButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                DataTable result;

                if (SelectAllRadio.IsChecked == true)
                {
                    result =
                        _repository.GetAllStudents();
                }
                else if (SelectByLastNameRadio.IsChecked == true)
                {
                    result =
                        _repository.GetStudentsByLastName(
                            LastNameTextBox.Text.Trim());
                }
                else
                {
                    result =
                        _repository.GetStudentsWithSpecialty();
                }

                SelectDataGrid.ItemsSource =
                    result.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion


        #region AGGREGATE

        private void ExecuteAggregateButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                DataTable result;

                if (AggregateRadio.IsChecked == true)
                {
                    result =
                        _repository.GetStatistics();
                }
                else if (GroupByRadio.IsChecked == true)
                {
                    result =
                        _repository.GetGroupsCount();
                }
                else if (HavingRadio.IsChecked == true)
                {
                    result =
                        _repository.GetGroupsHaving();
                }
                else if (AvgGradeRadio.IsChecked == true)
                {
                    decimal avg = 0;

                    decimal.TryParse(
                        AvgGradeThresholdTextBox.Text,
                        out avg);

                    result =
                        _repository.GetStudentsAverage(avg);
                }
                else if (OrderByRadio.IsChecked == true)
                {
                    result =
                        _repository.GetAllStudents();

                    result.DefaultView.Sort =
                        SortDescendingCheckBox.IsChecked == true
                        ? "Фамилия DESC"
                        : "Фамилия ASC";
                }
                else
                {
                    result =
                        _repository.GetAllStudents();
                }

                AggregateDataGrid.ItemsSource =
                    result.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion


        #region SUBQUERY

        private void ExecuteSubqueryButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                DataTable result;

                if (NonCorrelatedSubqueryRadio.IsChecked == true)
                {
                    result =
                        _repository.GetExcellentStudents();
                }
                else
                {
                    result =
                        _repository.GetStudentsWithAverage();
                }

                SubqueryDataGrid.ItemsSource =
                    result.DefaultView;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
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