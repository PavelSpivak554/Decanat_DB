using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;
using Microsoft.Data.SqlClient;

namespace DecanatApp.Views
{
    public partial class StudentDetailWindow : Window
    {
        private StudentRepository studentRepo;
        private DataTable allStudentsTable;
        private int currentIndex;
        private bool isEditMode;

        // Конструктор для добавления нового студента
        public StudentDetailWindow()
        {
            InitializeComponent();
            studentRepo = new StudentRepository();
            isEditMode = false;
            this.Title = "Добавление нового студента";
            LoadAllStudents();
        }

        // Конструктор для редактирования существующего
        public StudentDetailWindow(DataRow row) : this()
        {
            allStudentsTable = row.Table;
            currentIndex = allStudentsTable.Rows.IndexOf(row);
            isEditMode = true;
            this.Title = "Редактирование студента";
            LoadStudentData();
            UpdateNavButtons();
        }

        private void LoadAllStudents()
        {
            try
            {
                allStudentsTable = new StudentRepository().ReadAllStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void LoadStudentData()
        {
            if (allStudentsTable != null && currentIndex >= 0 && currentIndex < allStudentsTable.Rows.Count)
            {
                DataRow studentRow = allStudentsTable.Rows[currentIndex];
                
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
        }

        private void UpdateNavButtons()
        {
            btnPrev.IsEnabled = currentIndex > 0;
            btnNext.IsEnabled = currentIndex < allStudentsTable.Rows.Count - 1;
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (currentIndex > 0)
            {
                if (isEditMode && HasChanges())
                {
                    var result = MessageBox.Show("Сохранить изменения перед переходом?", 
                        "Вопрос", MessageBoxButton.YesNoCancel);
                    if (result == MessageBoxResult.Yes)
                        BtnSave_Click(sender, e);
                    else if (result == MessageBoxResult.Cancel)
                        return;
                }
                
                currentIndex--;
                LoadStudentData();
                UpdateNavButtons();
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (currentIndex < allStudentsTable.Rows.Count - 1)
            {
                if (isEditMode && HasChanges())
                {
                    var result = MessageBox.Show("Сохранить изменения перед переходом?", 
                        "Вопрос", MessageBoxButton.YesNoCancel);
                    if (result == MessageBoxResult.Yes)
                        BtnSave_Click(sender, e);
                    else if (result == MessageBoxResult.Cancel)
                        return;
                }
                
                currentIndex++;
                LoadStudentData();
                UpdateNavButtons();
            }
        }

        private bool HasChanges()
        {
            DataRow currentRow = allStudentsTable.Rows[currentIndex];
            return txtLastName.Text != currentRow["Фамилия"].ToString() ||
                   txtFirstName.Text != currentRow["Имя"].ToString() ||
                   txtMiddleName.Text != currentRow["Отчество"].ToString() ||
                   txtAddress.Text != currentRow["Адрес проживания"].ToString() ||
                   txtRegistration.Text != currentRow["Адрес прописки"].ToString() ||
                   txtPassport.Text != currentRow["Паспорт"].ToString() ||
                   txtRecordBook.Text != currentRow["Зачетка"].ToString() ||
                   txtGroup.Text != currentRow["Группа"].ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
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
                    int id = Convert.ToInt32(txtID.Text);
                    studentRepo.UpdateStudent(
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

                    // Обновляем DataTable
                    DataRow currentRow = allStudentsTable.Rows[currentIndex];
                    currentRow["Фамилия"] = txtLastName.Text;
                    currentRow["Имя"] = txtFirstName.Text;
                    currentRow["Отчество"] = txtMiddleName.Text;
                    currentRow["Адрес проживания"] = txtAddress.Text;
                    currentRow["Адрес прописки"] = txtRegistration.Text;
                    currentRow["Паспорт"] = txtPassport.Text;
                    currentRow["Зачетка"] = txtRecordBook.Text;
                    currentRow["Группа"] = txtGroup.Text;

                    MessageBox.Show("Данные студента обновлены!",
                                   "Успех", MessageBoxButton.OK,
                                   MessageBoxImage.Information);
                }
                else
                {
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
                    LoadAllStudents();
                    currentIndex = allStudentsTable.Rows.Count - 1;
                    LoadStudentData();
                    UpdateNavButtons();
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

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}