using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class SpecialtyDetailWindow : Window
    {
        private SpecialtiesRepository specialtyRepo;
        private DataRow specialtyRow;
        private bool isEditMode;

        public SpecialtyDetailWindow()
        {
            InitializeComponent();
            specialtyRepo = new SpecialtiesRepository();
            isEditMode = false;
        }

        public SpecialtyDetailWindow(DataRow row) : this()
        {
            specialtyRow = row;
            isEditMode = true;
            LoadSpecialtyData();
        }

        private void LoadSpecialtyData()
        {
            if (specialtyRow != null)
            {
                txtID.Text = specialtyRow["ID"].ToString();
                txtCode.Text = specialtyRow["Код"].ToString();
                txtName.Text = specialtyRow["Название"].ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtCode.Text))
                {
                    MessageBox.Show("Введите код специальности!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCode.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название специальности!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                string code = txtCode.Text.Trim();
                string name = txtName.Text.Trim();

                if (isEditMode)
                {
                    // Обновление существующей специальности
                    int id = Convert.ToInt32(txtID.Text);
                    specialtyRepo.UpdateSpecialty(id, code, name);
                    MessageBox.Show("Данные специальности успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление новой специальности
                    int newId = specialtyRepo.CreateSpecialty(code, name);
                    MessageBox.Show($"Специальность успешно добавлена! ID = {newId}", "Информация",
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