using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class EmployeesWindow : Window
    {
        private EmployeesRepository employeeRepo;
        private DataTable employeesTable;

        public EmployeesWindow()
        {
            InitializeComponent();
            employeeRepo = new EmployeesRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                employeesTable = employeeRepo.ReadAllEmployees();
                dgEmployees.ItemsSource = employeesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgEmployees_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового сотрудника
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            EmployeeDetailWindow detailWindow = new EmployeeDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного сотрудника
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgEmployees.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите сотрудника для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            EmployeeDetailWindow detailWindow = new EmployeeDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление сотрудника
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgEmployees.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string fullName = $"{selectedRow["Фамилия"]} {selectedRow["Имя"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сотрудника {fullName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    employeeRepo.DeleteEmployee(id);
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