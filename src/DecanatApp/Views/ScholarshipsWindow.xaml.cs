using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class ScholarshipsWindow : Window
    {
        private ScholarshipsRepository scholarshipRepo;
        private DataTable scholarshipsTable;

        public ScholarshipsWindow()
        {
            InitializeComponent();
            scholarshipRepo = new ScholarshipsRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                scholarshipsTable = scholarshipRepo.ReadAllScholarships();
                dgScholarships.ItemsSource = scholarshipsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgScholarships_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление новой стипендии
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ScholarshipDetailWindow detailWindow = new ScholarshipDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранной стипендии
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgScholarships.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите стипендию для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            ScholarshipDetailWindow detailWindow = new ScholarshipDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление стипендии
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgScholarships.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите стипендию для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string studentName = selectedRow["Студент"]?.ToString() ?? "неизвестного студента";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить стипендию для {studentName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    scholarshipRepo.DeleteScholarship(id);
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