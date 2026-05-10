using System;
using System.Data;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class SubjectDetailWindow : Window
    {
        private SubjectsRepository subjectRepo;
        private DataRow subjectRow;
        private bool isEditMode;

        public SubjectDetailWindow()
        {
            InitializeComponent();
            subjectRepo = new SubjectsRepository();
            isEditMode = false;
        }

        public SubjectDetailWindow(DataRow row) : this()
        {
            subjectRow = row;
            isEditMode = true;
            LoadSubjectData();
        }

        private void LoadSubjectData()
        {
            if (subjectRow != null)
            {
                txtID.Text = subjectRow["ID"].ToString();
                txtCode.Text = subjectRow["Код"].ToString();
                txtName.Text = subjectRow["Название"].ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtCode.Text))
                {
                    MessageBox.Show("Введите код предмета!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCode.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название предмета!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                string code = txtCode.Text.Trim();
                string name = txtName.Text.Trim();

                if (isEditMode)
                {
                    // Обновление существующего предмета
                    int id = Convert.ToInt32(txtID.Text);
                    subjectRepo.UpdateSubject(id, code, name);
                    MessageBox.Show("Данные предмета успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового предмета
                    int newId = subjectRepo.CreateSubject(code, name);
                    MessageBox.Show($"Предмет успешно добавлен! ID = {newId}", "Информация",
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