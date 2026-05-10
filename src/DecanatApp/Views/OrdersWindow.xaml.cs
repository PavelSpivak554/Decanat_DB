using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class OrdersWindow : Window
    {
        private OrdersRepository orderRepo;
        private DataTable ordersTable;

        public OrdersWindow()
        {
            InitializeComponent();
            orderRepo = new OrdersRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                ordersTable = orderRepo.ReadAllOrders();
                dgOrders.ItemsSource = ordersTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgOrders_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
        }

        // Добавление нового приказа
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OrderDetailWindow detailWindow = new OrderDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного приказа
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgOrders.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите приказ для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            OrderDetailWindow detailWindow = new OrderDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление приказа
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgOrders.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите приказ для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string orderInfo = $"Тип: {selectedRow["Название"]}, Студент: {selectedRow["ФИО_Студента"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить приказ?\n{orderInfo}",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    orderRepo.DeleteOrder(id);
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