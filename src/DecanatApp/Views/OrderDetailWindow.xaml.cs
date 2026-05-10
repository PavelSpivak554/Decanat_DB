using System;
using System.Data;
using System.Linq;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class OrderDetailWindow : Window
    {
        private OrdersRepository orderRepo;
        private DataRow orderRow;
        private bool isEditMode;

        public OrderDetailWindow()
        {
            InitializeComponent();
            orderRepo = new OrdersRepository();
            isEditMode = false;
            LoadComboBoxes();
        }

        public OrderDetailWindow(DataRow row) : this()
        {
            orderRow = row;
            isEditMode = true;
            LoadOrderData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загрузка студентов
                DataTable studentsTable = orderRepo.GetAllStudents();
                cboStudent.ItemsSource = studentsTable.DefaultView;

                // Загрузка типов приказов
                var orderTypes = new System.Collections.Generic.List<string>
                {
                    "Стипендия",
                    "Перевод",
                    "Отчисление",
                    "Зачисление"
                };
                cboOrderType.ItemsSource = orderTypes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderData()
        {
            if (orderRow != null)
            {
                txtID.Text = orderRow["ID"].ToString();

                // Установка даты
                if (orderRow["Дата"] != DBNull.Value)
                {
                    dpDate.SelectedDate = Convert.ToDateTime(orderRow["Дата"]);
                }

                // Установка выбранного типа приказа
                if (orderRow["Название"] != DBNull.Value)
                {
                    string orderType = orderRow["Название"].ToString();
                    cboOrderType.SelectedItem = orderType;
                }

                // Установка выбранного студента
                if (orderRow["ID_Студента"] != DBNull.Value)
                {
                    int studentId = Convert.ToInt32(orderRow["ID_Студента"]);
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
                if (cboStudent.SelectedItem == null)
                {
                    MessageBox.Show("Выберите студента!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboStudent.Focus();
                    return;
                }

                if (cboOrderType.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип приказа!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboOrderType.Focus();
                    return;
                }

                if (dpDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpDate.Focus();
                    return;
                }

                int studentId = (int)cboStudent.SelectedValue;
                string orderType = cboOrderType.SelectedItem.ToString();
                DateTime date = dpDate.SelectedDate.Value;

                if (isEditMode)
                {
                    // Обновление существующего приказа
                    int id = Convert.ToInt32(txtID.Text);
                    orderRepo.UpdateOrder(id, studentId, orderType, date);
                    MessageBox.Show("Данные приказа успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового приказа
                    int newId = orderRepo.CreateOrder(studentId, orderType, date);
                    MessageBox.Show($"Приказ успешно добавлен! ID = {newId}", "Информация",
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