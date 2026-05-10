using System;
using System.Data;
using System.Linq;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class ReportDetailWindow : Window
    {
        private ReportsRepository reportRepo;
        private EmployeesRepository employeeRepo;
        private DataRow reportRow;
        private bool isEditMode;

        public ReportDetailWindow()
        {
            InitializeComponent();
            reportRepo = new ReportsRepository();
            employeeRepo = new EmployeesRepository();
            isEditMode = false;
            LoadEmployees();
        }

        public ReportDetailWindow(DataRow row) : this()
        {
            reportRow = row;
            isEditMode = true;
            LoadReportData();
        }

        private void LoadEmployees()
        {
            try
            {
                DataTable employeesTable = employeeRepo.ReadAllEmployees();
                // Создаем колонку ФИО для отображения в ComboBox
                employeesTable.Columns.Add("ФИО", typeof(string), "Фамилия + ' ' + Имя + ' ' + Отчество");
                cboEmployee.ItemsSource = employeesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadReportData()
        {
            if (reportRow != null)
            {
                txtID.Text = reportRow["ID"].ToString();
                txtName.Text = reportRow["Название"].ToString();

                // Установка даты
                if (reportRow["Дата"] != DBNull.Value)
                {
                    dpDate.SelectedDate = Convert.ToDateTime(reportRow["Дата"]);
                }

                // Установка выбранного сотрудника (может быть NULL)
                if (reportRow["ID_Сотрудника"] != DBNull.Value)
                {
                    int employeeId = Convert.ToInt32(reportRow["ID_Сотрудника"]);
                    var selectedItem = cboEmployee.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == employeeId);
                    cboEmployee.SelectedItem = selectedItem;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название отчета!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                if (dpDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpDate.Focus();
                    return;
                }

                string name = txtName.Text.Trim();
                DateTime date = dpDate.SelectedDate.Value;
                int? employeeId = null;

                if (cboEmployee.SelectedItem != null)
                {
                    employeeId = (int)cboEmployee.SelectedValue;
                }

                if (isEditMode)
                {
                    // Обновление существующего отчета
                    int id = Convert.ToInt32(txtID.Text);
                    reportRepo.UpdateReport(id, name, date, employeeId);
                    MessageBox.Show("Данные отчета успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового отчета
                    int newId = reportRepo.CreateReport(name, date, employeeId);
                    MessageBox.Show($"Отчет успешно добавлен! ID = {newId}", "Информация",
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