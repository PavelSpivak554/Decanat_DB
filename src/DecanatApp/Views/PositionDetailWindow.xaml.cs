using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class PositionDetailWindow : Window
    {
        private PositionsRepository positionRepo;
        private DataRow positionRow;
        private bool isEditMode;

        public PositionDetailWindow()
        {
            InitializeComponent();
            positionRepo = new PositionsRepository();
            isEditMode = false;
        }

        public PositionDetailWindow(DataRow row) : this()
        {
            positionRow = row;
            isEditMode = true;
            LoadPositionData();
        }

        private void LoadPositionData()
        {
            if (positionRow != null)
            {
                txtID.Text = positionRow["ID"].ToString();
                txtName.Text = positionRow["Название"].ToString();
                txtSalary.Text = positionRow["Заработная_плата"].ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название должности!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSalary.Text))
                {
                    MessageBox.Show("Введите заработную плату!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSalary.Focus();
                    return;
                }

                // Проверка корректности ввода зарплаты
                if (!decimal.TryParse(txtSalary.Text, out decimal salary))
                {
                    MessageBox.Show("Введите корректное значение заработной платы!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSalary.Focus();
                    return;
                }

                if (salary < 0)
                {
                    MessageBox.Show("Заработная плата не может быть отрицательной!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSalary.Focus();
                    return;
                }

                string name = txtName.Text.Trim();

                if (isEditMode)
                {
                    // Обновление существующей должности
                    int id = Convert.ToInt32(txtID.Text);
                    positionRepo.UpdatePosition(id, name, salary);
                    MessageBox.Show("Данные должности успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление новой должности
                    int newId = positionRepo.CreatePosition(name, salary);
                    MessageBox.Show($"Должность успешно добавлена! ID = {newId}", "Информация",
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