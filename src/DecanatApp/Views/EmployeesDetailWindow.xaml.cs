using System;
using System.Data;
using System.Linq;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class EmployeeDetailWindow : Window
    {
        private EmployeesRepository employeeRepo;
        private PositionsRepository positionRepo;
        private DataRow employeeRow;
        private bool isEditMode;

        public EmployeeDetailWindow()
        {
            InitializeComponent();
            employeeRepo = new EmployeesRepository();
            positionRepo = new PositionsRepository();
            isEditMode = false;
            LoadPositions();
        }

        public EmployeeDetailWindow(DataRow row) : this()
        {
            employeeRow = row;
            isEditMode = true;
            LoadEmployeeData();
        }

        private void LoadPositions()
        {
            try
            {
                DataTable positionsTable = positionRepo.ReadAllPositions();
                cboPosition.ItemsSource = positionsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEmployeeData()
        {
            if (employeeRow != null)
            {
                txtID.Text = employeeRow["ID"].ToString();
                txtLastName.Text = employeeRow["Фамилия"].ToString();
                txtFirstName.Text = employeeRow["Имя"].ToString();
                txtMiddleName.Text = employeeRow["Отчество"].ToString();
                txtPassport.Text = employeeRow["Паспорт"].ToString();

                // Установка выбранной должности
                int positionId = Convert.ToInt32(employeeRow["ID_Должности"]);
                var selectedItem = cboPosition.Items.Cast<DataRowView>()
                    .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == positionId);
                cboPosition.SelectedItem = selectedItem;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Введите фамилию!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtLastName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Введите имя!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtFirstName.Focus();
                    return;
                }

                if (cboPosition.SelectedItem == null)
                {
                    MessageBox.Show("Выберите должность!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboPosition.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassport.Text))
                {
                    MessageBox.Show("Введите паспорт!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPassport.Focus();
                    return;
                }

                string lastName = txtLastName.Text.Trim();
                string firstName = txtFirstName.Text.Trim();
                string middleName = txtMiddleName.Text.Trim();
                string passport = txtPassport.Text.Trim();
                int positionId = (int)cboPosition.SelectedValue;

                if (isEditMode)
                {
                    // Обновление существующего сотрудника
                    int id = Convert.ToInt32(txtID.Text);
                    employeeRepo.UpdateEmployee(id, lastName, firstName, middleName, passport, positionId);
                    MessageBox.Show("Данные сотрудника успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового сотрудника
                    int newId = employeeRepo.CreateNewEmployee(lastName, firstName, middleName, passport, positionId);
                    MessageBox.Show($"Сотрудник успешно добавлен! ID = {newId}", "Информация",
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