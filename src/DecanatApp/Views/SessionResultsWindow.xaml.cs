using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class SessionResultsWindow : Window
    {
        private SessionResultsRepository sessionResultRepo;
        private DataTable sessionResultsTable;

        public SessionResultsWindow()
        {
            InitializeComponent();
            sessionResultRepo = new SessionResultsRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                sessionResultsTable = sessionResultRepo.ReadAllSessionResults();
                dgSessionResults.ItemsSource = sessionResultsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgSessionResults_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового результата
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SessionResultDetailWindow detailWindow = new SessionResultDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного результата
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgSessionResults.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите результат для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            SessionResultDetailWindow detailWindow = new SessionResultDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление результата
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgSessionResults.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите результат для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string resultInfo = $"Студент: {selectedRow["ФИО_Студента"]}, Предмет: {selectedRow["Предмет"]}, Статус: {selectedRow["Статус"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить результат?\n{resultInfo}",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    sessionResultRepo.DeleteSessionResult(id);
                    LoadData(); // Обновляем список
                    MessageBox.Show("Результат успешно удален!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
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