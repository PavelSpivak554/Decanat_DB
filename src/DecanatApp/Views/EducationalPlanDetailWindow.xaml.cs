using System;
using System.Data;
using System.Linq;
using System.Windows;
using DecanatApp.Repositories;

namespace DecanatApp.Views
{
    public partial class EducationalPlanDetailWindow : Window
    {
        private EducationalPlansRepository educationalPlanRepo;
        private SpecialtiesRepository specialtyRepo;
        private DataRow educationalPlanRow;
        private bool isEditMode;

        public EducationalPlanDetailWindow()
        {
            InitializeComponent();
            educationalPlanRepo = new EducationalPlansRepository();
            specialtyRepo = new SpecialtiesRepository();
            isEditMode = false;
            LoadSpecialties();
        }

        public EducationalPlanDetailWindow(DataRow row) : this()
        {
            educationalPlanRow = row;
            isEditMode = true;
            LoadEducationalPlanData();
        }

        private void LoadSpecialties()
        {
            try
            {
                DataTable specialtiesTable = specialtyRepo.ReadAllSpecialties();
                // Создаем колонку для отображения в ComboBox (Код + Название)
                specialtiesTable.Columns.Add("DisplayName", typeof(string), "Код + ' - ' + Название");
                cboSpecialty.ItemsSource = specialtiesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки специальностей: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEducationalPlanData()
        {
            if (educationalPlanRow != null)
            {
                txtID.Text = educationalPlanRow["ID"].ToString();
                txtName.Text = educationalPlanRow["Название"].ToString();

                // Установка курса
                if (educationalPlanRow["Курс"] != DBNull.Value)
                {
                    txtCourse.Text = educationalPlanRow["Курс"].ToString();
                }

                // Установка выбранной специальности
                if (educationalPlanRow["ID_Специальности"] != DBNull.Value)
                {
                    int specialtyId = Convert.ToInt32(educationalPlanRow["ID_Специальности"]);
                    var selectedItem = cboSpecialty.Items.Cast<DataRowView>()
                        .FirstOrDefault(item => Convert.ToInt32(item["ID"]) == specialtyId);
                    cboSpecialty.SelectedItem = selectedItem;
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
                    MessageBox.Show("Введите название учебного плана!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCourse.Text))
                {
                    MessageBox.Show("Введите курс!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCourse.Focus();
                    return;
                }

                if (!int.TryParse(txtCourse.Text, out int course))
                {
                    MessageBox.Show("Курс должен быть целым числом!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCourse.Focus();
                    return;
                }

                if (course < 1 || course > 6)
                {
                    MessageBox.Show("Курс должен быть от 1 до 6!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtCourse.Focus();
                    return;
                }

                if (cboSpecialty.SelectedItem == null)
                {
                    MessageBox.Show("Выберите специальность!", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    cboSpecialty.Focus();
                    return;
                }

                string name = txtName.Text.Trim();
                int specialtyId = (int)cboSpecialty.SelectedValue;

                if (isEditMode)
                {
                    // Обновление существующего учебного плана
                    int id = Convert.ToInt32(txtID.Text);
                    educationalPlanRepo.UpdateEducationalPlan(id, specialtyId, course, name);
                    MessageBox.Show("Данные учебного плана успешно обновлены!", "Информация",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление нового учебного плана
                    int newId = educationalPlanRepo.CreateEducationalPlan(specialtyId, course, name);
                    MessageBox.Show($"Учебный план успешно добавлен! ID = {newId}", "Информация",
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