using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class SpecialtiesWindow : Window
    {
        private SpecialtiesRepository specialtyRepo;
        private DataTable specialtiesTable;

        public SpecialtiesWindow()
        {
            InitializeComponent();
            specialtyRepo = new SpecialtiesRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                specialtiesTable = specialtyRepo.ReadAllSpecialties();
                dgSpecialties.ItemsSource = specialtiesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgSpecialties_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление новой специальности
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SpecialtyDetailWindow detailWindow = new SpecialtyDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранной специальности
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgSpecialties.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите специальность для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            SpecialtyDetailWindow detailWindow = new SpecialtyDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление специальности
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgSpecialties.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите специальность для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string specialtyName = $"{selectedRow["Код"]} - {selectedRow["Название"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить специальность {specialtyName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    specialtyRepo.DeleteSpecialty(id);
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