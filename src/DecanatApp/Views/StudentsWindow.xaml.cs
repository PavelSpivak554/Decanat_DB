using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories; // Изменен namespace

namespace DecanatApp.Views
{
    public partial class StudentsWindow : Window
    {
        private StudentRepository studentRepo; // Изменен тип с DatabaseService на StudentRepository
        private DataTable studentsTable;

        public StudentsWindow()
        {
            InitializeComponent();
            studentRepo = new StudentRepository(); // Изменено создание
            LoadData();
        }

        // Загрузка данных (аналог Fill в WinForms)
        private void LoadData()
        {
            try
            {
                studentsTable = studentRepo.ReadAllStudents(); // Изменен вызов метода (было GetStudents, стало ReadAllStudents)
                dgStudents.ItemsSource = studentsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик выбора строки в DataGrid
        private void DgStudents_SelectionChanged(object sender,
                                                  System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        // Добавление нового студента
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            StudentDetailWindow detailWindow = new StudentDetailWindow();
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Редактирование выбранного студента
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgStudents.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите студента для редактирования!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            StudentDetailWindow detailWindow = new StudentDetailWindow(selectedRow.Row);
            detailWindow.Owner = this;

            if (detailWindow.ShowDialog() == true)
            {
                LoadData(); // Обновляем список
            }
        }

        // Удаление студента
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dgStudents.SelectedItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Выберите студента для удаления!",
                               "Предупреждение", MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            string fullName = $"{selectedRow["Фамилия"]} {selectedRow["Имя"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить студента {fullName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(selectedRow["ID"]);
                    studentRepo.DeleteStudent(id); // Изменен вызов метода (метод остался с тем же именем)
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