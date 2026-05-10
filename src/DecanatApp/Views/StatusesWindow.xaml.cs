using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class StatusesWindow : Window
    {
        private StatusesRepository statusRepo;
        private DataTable statusesTable;

        public StatusesWindow()
        {
            InitializeComponent();
            statusRepo = new StatusesRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                statusesTable = statusRepo.ReadAllStatuses();
                dgStatuses.ItemsSource = statusesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Закрытие окна
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}