using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class SubjectsWindow : Window
    {
        private SubjectsRepository subjectRepo;
        private DataTable subjectsTable;

        public SubjectsWindow()
        {
            InitializeComponent();
            subjectRepo = new SubjectsRepository();
            LoadData();
        }

        // Загрузка данных
        private void LoadData()
        {
            try
            {
                subjectsTable = subjectRepo.ReadAllSubjects();
                dgSubjects.ItemsSource = subjectsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgSubjects_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового предмета
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SubjectDetailWindow detailWindow = new SubjectDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного предмета
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgSubjects.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите предмет для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            SubjectDetailWindow detailWindow = new SubjectDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление предмета
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgSubjects.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите предмет для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string subjectName = selectedRow["Название"].ToString();

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить предмет '{subjectName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    subjectRepo.DeleteSubject(id);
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