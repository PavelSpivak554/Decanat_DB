// ScholarshipTypeDetailWindow.xaml.cs
using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class ScholarshipTypeDetailWindow : Window
    {
        private ScholarshipTypesRepository scholarshipTypeRepo;
        private DataRow scholarshipTypeRow;
        private bool isEditMode;

        public ScholarshipTypeDetailWindow()
        {
            InitializeComponent();
            scholarshipTypeRepo = new ScholarshipTypesRepository();
            isEditMode = false;
        }

        public ScholarshipTypeDetailWindow(DataRow row) : this()
        {
            scholarshipTypeRow = row;
            isEditMode = true;
            LoadScholarshipTypeData();
        }

        private void LoadScholarshipTypeData()
        {
            if (scholarshipTypeRow != null)
            {
                txtID.Text = scholarshipTypeRow["ID"].ToString();
                txtName.Text = scholarshipTypeRow["Наименование"].ToString();

                // Установка размера (может быть NULL)
                if (scholarshipTypeRow["Размер"] != DBNull.Value)
                {
                    txtAmount.Text = Convert.ToDecimal(scholarshipTypeRow["Размер"]).ToString("F2");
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
                    MessageBox.Show("Введите наименование типа стипендии!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                string name = txtName.Text.Trim();
                decimal? amount = null;

                if (!string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    if (decimal.TryParse(txtAmount.Text, out decimal parsedAmount))
                    {
                        if (parsedAmount < 0)
                        {
                            MessageBox.Show("Размер стипендии не может быть отрицательным!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtAmount.Focus();
                            return;
                        }
                        amount = parsedAmount;
                    }
                    else
                    {
                        MessageBox.Show("Введите корректное число для размера стипендии!", "Ошибка",
                                       MessageBoxButton.OK, MessageBoxImage.Warning);
                        txtAmount.Focus();
                        return;
                    }
                }

                if (isEditMode)
                {
                    // Обновление существующего типа стипендии
                    int id = Convert.ToInt32(txtID.Text);
                    scholarshipTypeRepo.UpdateScholarshipType(id, name, amount);
                    MessageBox.Show("Данные типа стипендии успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового типа стипендии
                    int newId = scholarshipTypeRepo.CreateScholarshipType(name, amount);
                    MessageBox.Show($"Тип стипендии успешно добавлен! ID = {newId}", "Информация",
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