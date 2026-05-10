using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class PositionsWindow : Window
    {
        private PositionsRepository positionRepo;
        private DataTable positionsTable;

        public PositionsWindow()
        {
            InitializeComponent();
            positionRepo = new PositionsRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                positionsTable = positionRepo.ReadAllPositions();
                dgPositions.ItemsSource = positionsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgPositions_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление новой должности
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            PositionDetailWindow detailWindow = new PositionDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранной должности
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgPositions.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите должность для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            PositionDetailWindow detailWindow = new PositionDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление должности
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgPositions.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите должность для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string positionName = selectedRow["Название"].ToString();

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить должность \"{positionName}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    positionRepo.DeletePosition(id);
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