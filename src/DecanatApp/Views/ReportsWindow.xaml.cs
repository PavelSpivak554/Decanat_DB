using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class ReportsWindow : Window
    {
        private ReportsRepository reportRepo;
        private DataTable reportsTable;

        public ReportsWindow()
        {
            InitializeComponent();
            reportRepo = new ReportsRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                reportsTable = reportRepo.ReadAllReports();
                dgReports.ItemsSource = reportsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgReports_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового отчета
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ReportDetailWindow detailWindow = new ReportDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного отчета
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgReports.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите отчет для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            ReportDetailWindow detailWindow = new ReportDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление отчета
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgReports.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите отчет для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string reportName = selectedRow["Название"].ToString();

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить отчет '{reportName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    reportRepo.DeleteReport(id);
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