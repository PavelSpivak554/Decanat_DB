using System;
using System.Data;
using System.Linq;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class ScholarshipDetailWindow : Window
    {
        private ScholarshipsRepository scholarshipRepo;
        private ScholarshipTypesRepository typeRepo;
        private StudentRepository studentRepo;
        private DataRow scholarshipRow;
        private bool isEditMode;

        public ScholarshipDetailWindow()
        {
            InitializeComponent();
            scholarshipRepo = new ScholarshipsRepository();
            typeRepo = new ScholarshipTypesRepository();
            studentRepo = new StudentRepository();
            isEditMode = false;
            LoadScholarshipTypes();
            LoadStudents();
        }

        public ScholarshipDetailWindow(DataRow row) : this()
        {
            scholarshipRow = row;
            isEditMode = true;
            LoadScholarshipData();
        }

        private void LoadScholarshipTypes()
        {
            try
            {
                DataTable typesTable = typeRepo.ReadAllScholarshipTypes();
                cboScholarshipType.ItemsSource = typesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов стипендий: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStudents()
        {
            try
            {
                DataTable studentsTable = studentRepo.ReadAllStudents();
                // Создаем колонку ФИО для отображения в ComboBox
                studentsTable.Columns.Add("ФИО", typeof(string), "Фамилия + ' ' + Имя + ' ' + Отчество + ' (' + Группа + ')'");
                cboStudent.ItemsSource = studentsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки студентов: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadScholarshipData()
        {
            if (scholarshipRow != null)
            {
                txtID.Text = scholarshipRow["ID"].ToString();

                // Установка даты
                if (scholarshipRow["Дата"] != DBNull.Value)
                {
                    dpDate.SelectedDate = Convert.ToDateTime(scholarshipRow["Дата"]);
                }

                // Установка выбранного типа стипендии
                if (scholarshipRow["ID_Типа"] != DBNull.Value)
                {
                    int typeId = Convert.ToInt32(scholarshipRow["ID_Типа"]);
                    var selectedItem = cboScholarshipType.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == typeId);
                    cboScholarshipType.SelectedItem = selectedItem;
                }

                // Установка выбранного студента
                if (scholarshipRow["ID_Студента"] != DBNull.Value)
                {
                    int studentId = Convert.ToInt32(scholarshipRow["ID_Студента"]);
                    var selectedItem = cboStudent.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == studentId);
                    cboStudent.SelectedItem = selectedItem;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (cboScholarshipType.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип стипендии!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboScholarshipType.Focus();
                    return;
                }

                if (cboStudent.SelectedItem == null)
                {
                    MessageBox.Show("Выберите студента!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboStudent.Focus();
                    return;
                }

                DateTime? date = dpDate.SelectedDate;
                int typeId = (int)cboScholarshipType.SelectedValue;
                int studentId = (int)cboStudent.SelectedValue;

                if (isEditMode)
                {
                    // Обновление существующей стипендии
                    int id = Convert.ToInt32(txtID.Text);
                    scholarshipRepo.UpdateScholarship(id, date, typeId, studentId);
                    MessageBox.Show("Данные стипендии успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление новой стипендии
                    int newId = scholarshipRepo.CreateScholarship(date, typeId, studentId);
                    MessageBox.Show($"Стипендия успешно добавлена! ID = {newId}", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}