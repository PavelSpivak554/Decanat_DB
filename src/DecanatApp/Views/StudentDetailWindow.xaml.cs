using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;
using Microsoft.Data.SqlClient; // Изменен namespace

namespace DecanatApp.Views
{
    public partial class StudentDetailWindow : Window
    {
        private StudentRepository studentRepo; // Изменен тип на StudentRepository
        private DataRow studentRow; // Данные для редактирования
        private bool isEditMode;

        // Конструктор для добавления нового студента
        public StudentDetailWindow()
        {
            InitializeComponent();
            studentRepo = new StudentRepository(); // Изменено создание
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
                    studentRepo.UpdateStudent(  // Изменен вызов метода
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
                    studentRepo.CreateNewStudent(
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
            catch (SqlException ex)
            {
                if (ex.Message.Contains("CK_Студент"))  
                    MessageBox.Show("Неверный формат паспорта! Используйте формат: 1234 567890");
                else if (ex.Message.Contains("FK_"))
                    MessageBox.Show("Связанные данные не найдены (проверьте группу)");
                else
                    MessageBox.Show($"Ошибка базы данных: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Непредвиденная ошибка.");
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