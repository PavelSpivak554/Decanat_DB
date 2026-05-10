using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class StatementsWindow : Window
    {
        private StatementsRepository statementRepo;
        private DataTable statementsTable;

        public StatementsWindow()
        {
            InitializeComponent();
            statementRepo = new StatementsRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                statementsTable = statementRepo.ReadAllStatements();
                dgStatements.ItemsSource = statementsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgStatements_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление новой ведомости
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            StatementDetailWindow detailWindow = new StatementDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранной ведомости
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgStatements.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите ведомость для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            StatementDetailWindow detailWindow = new StatementDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление ведомости
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgStatements.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите ведомость для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string statementInfo = $"Предмет: {selectedRow["Предмет"]}, Дата: {selectedRow["Дата"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить ведомость?\n{statementInfo}",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    statementRepo.DeleteStatement(id);
                    LoadData(); // Обновляем список
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                                   "Ошибка", MessageBoxButton.OK,
                                   MessageBoxImage.Error);
                }
            }
        }

        // Обновление данных
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}