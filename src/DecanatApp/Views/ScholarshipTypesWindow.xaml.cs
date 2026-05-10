// ScholarshipTypesWindow.xaml.cs
using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class ScholarshipTypesWindow : Window
    {
        private ScholarshipTypesRepository scholarshipTypeRepo;
        private DataTable scholarshipTypesTable;

        public ScholarshipTypesWindow()
        {
            InitializeComponent();
            scholarshipTypeRepo = new ScholarshipTypesRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                scholarshipTypesTable = scholarshipTypeRepo.ReadAllScholarshipTypes();
                dgScholarshipTypes.ItemsSource = scholarshipTypesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgScholarshipTypes_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового типа стипендии
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ScholarshipTypeDetailWindow detailWindow = new ScholarshipTypeDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного типа стипендии
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgScholarshipTypes.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите тип стипендии для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            ScholarshipTypeDetailWindow detailWindow = new ScholarshipTypeDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление типа стипендии
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgScholarshipTypes.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите тип стипендии для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string scholarshipTypeName = selectedRow["Наименование"].ToString();

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить тип стипендии '{scholarshipTypeName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    scholarshipTypeRepo.DeleteScholarshipType(id);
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