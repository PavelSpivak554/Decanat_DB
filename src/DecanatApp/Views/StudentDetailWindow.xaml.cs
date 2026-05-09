// Views/StudentDetailWindow.xaml.cs
using System;
using System.Data;
using System.Windows;
using DecanatApp.Services;

namespace DecanatApp.Views
{
    public partial class StudentDetailWindow : Window
    {
        private DatabaseService dbService;
        private DataRow studentRow; // Данные для редактирования
        private bool isEditMode;

        // Конструктор для добавления нового студента
        public StudentDetailWindow()
        {
            InitializeComponent();
            dbService = new DatabaseService();
            isEditMode = false;
            this.Title = "Добавление нового студента";
        }

        // Конструктор для редактирования существующего
        public StudentDetailWindow(DataRow row) : this()
        {
            studentRow = row;
            isEditMode = true;
            this.Title = "Редактирование студента";
            LoadStudentData();
        }

        // Загрузка данных студента в поля
        private void LoadStudentData()
        {
            txtID.Text = studentRow["ID"].ToString();
            txtLastName.Text = studentRow["Фамилия"].ToString();
            txtFirstName.Text = studentRow["Имя"].ToString();
            txtMiddleName.Text = studentRow["Отчество"].ToString();
            txtAddress.Text = studentRow["Адрес проживания"].ToString();
            txtRegistration.Text = studentRow["Адрес прописки"].ToString();
            txtPassport.Text = studentRow["Паспорт"].ToString();
            txtRecordBook.Text = studentRow["Зачетка"].ToString();
            txtGroup.Text = studentRow["Группа"].ToString();
        }

        // Сохранение данных
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Фамилия и Имя обязательны для заполнения!",
                                   "Ошибка валидации", MessageBoxButton.OK,
                                   MessageBoxImage.Warning);
                    return;
                }

                if (isEditMode)
                {
                    // Обновление
                    int id = Convert.ToInt32(txtID.Text);
                    dbService.UpdateStudent(
                        id,
                        txtLastName.Text,
                        txtFirstName.Text,
                        txtMiddleName.Text,
                        txtAddress.Text,
                        txtRegistration.Text,
                        txtPassport.Text,
                        txtRecordBook.Text,
                        txtGroup.Text
                    );

                    MessageBox.Show("Данные студента обновлены!",
                                   "Успех", MessageBoxButton.OK,
                                   MessageBoxImage.Information);
                }
                else
                {
                    // Добавление
                    dbService.AddStudent(
                        txtLastName.Text,
                        txtFirstName.Text,
                        txtMiddleName.Text,
                        txtAddress.Text,
                        txtRegistration.Text,
                        txtPassport.Text,
                        txtRecordBook.Text,
                        txtGroup.Text
                    );

                    MessageBox.Show("Новый студент добавлен!",
                                   "Успех", MessageBoxButton.OK,
                                   MessageBoxImage.Information);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        // Отмена
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}