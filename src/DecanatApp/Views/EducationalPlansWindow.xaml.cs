using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class EducationalPlansWindow : Window
    {
        private EducationalPlansRepository educationalPlanRepo;
        private DataTable educationalPlansTable;

        public EducationalPlansWindow()
        {
            InitializeComponent();
            educationalPlanRepo = new EducationalPlansRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                educationalPlansTable = educationalPlanRepo.ReadAllEducationalPlans();
                dgEducationalPlans.ItemsSource = educationalPlansTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgEducationalPlans_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового учебного плана
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            EducationalPlanDetailWindow detailWindow = new EducationalPlanDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного учебного плана
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgEducationalPlans.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите учебный план для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            EducationalPlanDetailWindow detailWindow = new EducationalPlanDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление учебного плана
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgEducationalPlans.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите учебный план для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string planName = selectedRow["Название"].ToString();

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить учебный план '{planName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    educationalPlanRepo.DeleteEducationalPlan(id);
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