using System;
using System.Data;
using System.Linq;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class StatementDetailWindow : Window
    {
        private StatementsRepository statementRepo;
        private DataRow statementRow;
        private bool isEditMode;

        public StatementDetailWindow()
        {
            InitializeComponent();
            statementRepo = new StatementsRepository();
            isEditMode = false;
            LoadComboBoxes();
        }

        public StatementDetailWindow(DataRow row) : this()
        {
            statementRow = row;
            isEditMode = true;
            LoadStatementData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загрузка предметов
                DataTable subjectsTable = statementRepo.GetAllSubjects();
                cboSubject.ItemsSource = subjectsTable.DefaultView;

                // Загрузка сотрудников
                DataTable employeesTable = statementRepo.GetAllEmployees();
                cboEmployee.ItemsSource = employeesTable.DefaultView;

                // Загрузка учебных планов
                DataTable plansTable = statementRepo.GetAllStudyPlans();
                cboPlan.ItemsSource = plansTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatementData()
        {
            if (statementRow != null)
            {
                txtID.Text = statementRow["ID"].ToString();

                // Установка даты
                if (statementRow["Дата"] != DBNull.Value)
                {
                    dpDate.SelectedDate = Convert.ToDateTime(statementRow["Дата"]);
                }

                // Установка выбранного предмета
                if (statementRow["ID_Предмета"] != DBNull.Value)
                {
                    int subjectId = Convert.ToInt32(statementRow["ID_Предмета"]);
                    var selectedItem = cboSubject.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == subjectId);
                    cboSubject.SelectedItem = selectedItem;
                }

                // Установка выбранного сотрудника
                if (statementRow["ID_Сотрудника"] != DBNull.Value)
                {
                    int employeeId = Convert.ToInt32(statementRow["ID_Сотрудника"]);
                    var selectedItem = cboEmployee.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == employeeId);
                    cboEmployee.SelectedItem = selectedItem;
                }

                // Установка выбранного учебного плана
                if (statementRow["ID_Плана"] != DBNull.Value)
                {
                    int planId = Convert.ToInt32(statementRow["ID_Плана"]);
                    var selectedItem = cboPlan.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == planId);
                    cboPlan.SelectedItem = selectedItem;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (dpDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpDate.Focus();
                    return;
                }

                if (cboSubject.SelectedItem == null)
                {
                    MessageBox.Show("Выберите предмет!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboSubject.Focus();
                    return;
                }

                if (cboEmployee.SelectedItem == null)
                {
                    MessageBox.Show("Выберите сотрудника!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboEmployee.Focus();
                    return;
                }

                if (cboPlan.SelectedItem == null)
                {
                    MessageBox.Show("Выберите учебный план!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboPlan.Focus();
                    return;
                }

                DateTime date = dpDate.SelectedDate.Value;
                int subjectId = (int)cboSubject.SelectedValue;
                int employeeId = (int)cboEmployee.SelectedValue;
                int planId = (int)cboPlan.SelectedValue;

                if (isEditMode)
                {
                    // Обновление существующей ведомости
                    int id = Convert.ToInt32(txtID.Text);
                    statementRepo.UpdateStatement(id, date, subjectId, employeeId, planId);
                    MessageBox.Show("Данные ведомости успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление новой ведомости
                    int newId = statementRepo.CreateStatement(date, subjectId, employeeId, planId);
                    MessageBox.Show($"Ведомость успешно добавлена! ID = {newId}", "Информация",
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